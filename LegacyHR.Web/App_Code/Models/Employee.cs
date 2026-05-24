using System;

namespace LegacyHR.Web.Models
{
    [Serializable]
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public int DepartmentId { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public int? ManagerId { get; set; }
        public string PhotoPath { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public string FullName
        {
            get { return (FirstName ?? string.Empty) + " " + (LastName ?? string.Empty); }
        }
    }
}
