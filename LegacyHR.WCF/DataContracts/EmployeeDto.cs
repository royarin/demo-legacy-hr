using System.Runtime.Serialization;

namespace LegacyHR.WCF.DataContracts
{
    [DataContract]
    public class EmployeeDto
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string FirstName { get; set; }

        [DataMember]
        public string LastName { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public int DepartmentId { get; set; }

        [DataMember]
        public string Position { get; set; }

        [DataMember]
        public bool IsActive { get; set; }
    }
}
