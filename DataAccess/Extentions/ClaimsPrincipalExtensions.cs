using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Extentions
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserDepartmentId(this ClaimsPrincipal principal)
        {
            return principal?.FindFirst("DepartmentId").Value;
        }

        public static string GetUserDepartmentName(this ClaimsPrincipal principal)
        {
            return principal?.FindFirst("DepartmentName")?.Value;
        }

        public static bool IsInDepartment(this ClaimsPrincipal principal, string departmentId)
        {
            var userDepartmentId = principal.GetUserDepartmentId();
            return userDepartmentId == departmentId;
        }

        public static bool IsSuperAdmin(this ClaimsPrincipal principal)
        {
            return principal?.IsInRole("SuperAdmin") == true;
        }
    }
}
