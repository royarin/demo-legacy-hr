using System.Runtime.Serialization;

namespace LegacyHR.WCF.DataContracts
{
    [DataContract]
    public class DepartmentDto
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public int? ManagerId { get; set; }

        [DataMember]
        public int? ParentDepartmentId { get; set; }

        [DataMember]
        public bool IsActive { get; set; }
    }
}
