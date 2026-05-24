using System;

namespace LegacyHR.Web.Models
{
    [Serializable]
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int? ManagerId { get; set; }
        public int? ParentDepartmentId { get; set; }
        public bool IsActive { get; set; }
    }
}
