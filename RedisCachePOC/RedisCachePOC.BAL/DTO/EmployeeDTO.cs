using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisCachePOC.BAL.DTO
{
    public class EmployeeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    public class EmployeeCreateDTO
    {
        public string Name { get; set; }
        public int DepartmentId { get; set; }
    }

    public class EmployeeUpdateDTO : EmployeeCreateDTO
    {
        public int Id { get; set; } 
    }
}
