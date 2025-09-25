using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RedisCachePOC.BAL.DTO;
using RedisCachePOC.BAL.Helpers;
using RedisCachePOC.DAL.Models;
using StackExchange.Redis;

namespace RedisCachePOC.BAL.Service
{
    public interface IEmployeeService
    {
        List<EmployeeDTO> GetAllEmployees();
        Task<EmployeeDTO?> GetByIdAsync(int id);
        Task<long> AddAsync(EmployeeCreateDTO employee);
        Task<long?> UpdateAsync(EmployeeUpdateDTO employee);
        Task<bool> DeleteAsync(int id);
        Task<List<EmployeeDTO>> GetAllAsync();
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeCacheeContext _dbContext;
        private readonly IDatabase _redisDb;
        private readonly IConnectionMultiplexer _redis;

        public EmployeeService(EmployeeCacheeContext employeeCacheeContext, IConnectionMultiplexer redis)
        {
            _dbContext = employeeCacheeContext;
            _redis = redis;
            _redisDb = redis.GetDatabase();
        }

        public List<EmployeeDTO> GetAllEmployees()
        {
            return _dbContext.Employees.Select(k => new EmployeeDTO
            {
                Id = k.Id,
                Name = k.Name,
                DepartmentId = (int)k.DepartmentId,
                DepartmentName = k.Department.Name
            }).ToList();
        }

        public async Task<EmployeeDTO?> GetByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.EmployeeKeyPrefix}{id}";
             
            var cached = await _redisDb.StringGetAsync(cacheKey);
            if (cached.HasValue)
            {
                return JsonSerializer.Deserialize<EmployeeDTO>(cached!);
            }
             
            var employee = await _dbContext.Employees
                .Include(e => e.Department)
                .Select(k => new EmployeeDTO
                {
                    Id = k.Id,
                    Name = k.Name,
                    DepartmentId = (int)k.DepartmentId,
                    DepartmentName = k.Department.Name,
                })
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee != null)
            {
                await _redisDb.StringSetAsync(cacheKey, JsonSerializer.Serialize(employee), TimeSpan.FromMinutes(5));
            }

            return employee;
        }

        public async Task<long> AddAsync(EmployeeCreateDTO model)
        {
            Employee employee = new Employee
            {
                Name = model.Name,
                DepartmentId = model.DepartmentId
            };
            _dbContext.Employees.Add(employee);
            await _dbContext.SaveChangesAsync();
 
            var employeeKey = $"{CacheKeys.EmployeeKeyPrefix}{employee.Id}";
            //await _redisDb.StringSetAsync(employeeKey, JsonSerializer.Serialize(employee));
            //await _redisDb.KeyDeleteAsync(employeeKey);
            //await _redisDb.KeyDeleteAsync(CacheKeys.AllEmployeesKey);

            InvalidateCaches();

            return employee.Id;
        }

        public async Task<long?> UpdateAsync(EmployeeUpdateDTO model)
        {
            var existing = await _dbContext.Employees.FindAsync(model.Id);
            if (existing == null) return null;

            existing.Name = model.Name;
            existing.DepartmentId = model.DepartmentId;
            await _dbContext.SaveChangesAsync();
             
            var employeeKey = $"{CacheKeys.EmployeeKeyPrefix}{existing.Id}";
            //await _redisDb.StringSetAsync(employeeKey, JsonSerializer.Serialize(existing));
            //await _redisDb.KeyDeleteAsync(employeeKey);
            //await _redisDb.KeyDeleteAsync(CacheKeys.AllEmployeesKey);

            InvalidateCaches();

            return existing.Id;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _dbContext.Employees.FindAsync(id);
            if (existing == null) return false;

            _dbContext.Employees.Remove(existing);
            await _dbContext.SaveChangesAsync();
             
            var employeeKey = $"{CacheKeys.EmployeeKeyPrefix}{id}";
            //await _redisDb.KeyDeleteAsync(employeeKey);

            //// Invalidate GetAll cache
            //await _redisDb.KeyDeleteAsync(CacheKeys.AllEmployeesKey);

            InvalidateCaches();

            return true;
        }

        public async Task<List<EmployeeDTO>> GetAllAsync()
        {
            var cacheKey = CacheKeys.AllEmployeesKey;
             
            var cached = await _redisDb.StringGetAsync(cacheKey);
            if (cached.HasValue)
            {
                return JsonSerializer.Deserialize<List<EmployeeDTO>>(cached!) ?? new List<EmployeeDTO>();
            }
             
            var employees = await _dbContext.Employees
                .Include(e => e.Department)
                .Select(k => new EmployeeDTO
                {
                    Id = k.Id,
                    Name = k.Name,
                    DepartmentId = (int)k.DepartmentId,
                    DepartmentName = k.Department.Name,
                })
                .ToListAsync();

            if (employees.Any())
            {
                await _redisDb.StringSetAsync(cacheKey, JsonSerializer.Serialize(employees), TimeSpan.FromMinutes(5));
            }

            return employees;
        }
        public void InvalidateCaches()
        {
            var server = _redis.GetServer("localhost", 6379);
            foreach (var key in server.Keys(pattern: "employee:*"))
            {
                _redisDb.KeyDelete(key);
            } 
        }

    }
}
 