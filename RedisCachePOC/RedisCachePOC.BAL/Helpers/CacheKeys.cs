using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisCachePOC.BAL.Helpers
{
    public class CacheKeys
    {
        public const string EmployeeKeyPrefix = "employee:getemployee:";
        //public const string DepartmentKeyPrefix = "department:";
        public const string AllEmployeesKey = "employee:AllEmployeeKey";
    }
}
