using System;

namespace LegacyHR.WCF.Core
{
    public static class HrAccessRules
    {
        public static bool CanManageEmployees(string roleName)
        {
            return IsRole(roleName, "Admin", "HR");
        }

        public static bool CanViewReports(string roleName)
        {
            return IsRole(roleName, "Admin", "HR");
        }

        public static bool CanEditDepartments(string roleName)
        {
            return IsRole(roleName, "Admin", "HR");
        }

        public static bool CanApproveLeave(string roleName, int? userDepartmentId, int employeeDepartmentId)
        {
            if (CanManageEmployees(roleName))
            {
                return true;
            }

            return IsRole(roleName, "Manager") && userDepartmentId.HasValue && userDepartmentId.Value == employeeDepartmentId;
        }

        public static bool CanAccessDepartmentScope(string roleName, int? userDepartmentId, int departmentId)
        {
            if (CanManageEmployees(roleName))
            {
                return true;
            }

            if (userDepartmentId.HasValue && userDepartmentId.Value > 0)
            {
                return userDepartmentId.Value == departmentId;
            }

            return false;
        }

        private static bool IsRole(string roleName, params string[] allowedRoles)
        {
            var normalized = HrBusinessRules.NormalizeText(roleName);
            foreach (var allowedRole in allowedRoles)
            {
                if (string.Equals(normalized, allowedRole, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
