using System;
using System.Collections.Generic;

namespace LegacyHR.Web.Services
{
    public static class HrDomainService
    {
        public static int CalculateInclusiveLeaveDays(DateTime startDate, DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
            {
                throw new ArgumentException("End date must be on or after start date.", "endDate");
            }

            return (endDate.Date - startDate.Date).Days + 1;
        }

        public static string NormalizeDepartmentCode(string code)
        {
            return string.IsNullOrWhiteSpace(code) ? string.Empty : code.Trim().ToUpperInvariant();
        }

        public static string NormalizeText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
        }

        public static string BuildDisplayName(string firstName, string lastName)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                parts.Add(firstName.Trim());
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                parts.Add(lastName.Trim());
            }

            return parts.Count == 0 ? string.Empty : string.Join(" ", parts.ToArray());
        }

        public static bool CanManageEmployees(string roleName)
        {
            return IsInRole(roleName, "Admin", "HR");
        }

        public static bool CanAccessDepartmentScope(string roleName, int? userDepartmentId, int employeeDepartmentId)
        {
            if (CanManageEmployees(roleName))
            {
                return true;
            }

            if (string.Equals(NormalizeText(roleName), "Manager", StringComparison.OrdinalIgnoreCase) && userDepartmentId.HasValue)
            {
                return userDepartmentId.Value == employeeDepartmentId;
            }

            return false;
        }

        private static bool IsInRole(string roleName, params string[] allowedRoles)
        {
            var normalizedRole = NormalizeText(roleName);
            foreach (var allowedRole in allowedRoles)
            {
                if (string.Equals(normalizedRole, allowedRole, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
