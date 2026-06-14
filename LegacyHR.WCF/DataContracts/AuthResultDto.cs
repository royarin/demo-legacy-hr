using System.Runtime.Serialization;

namespace LegacyHR.WCF.DataContracts
{
    [DataContract]
    public class AuthResultDto
    {
        [DataMember]
        public bool IsAuthenticated { get; set; }

        [DataMember]
        public int UserId { get; set; }

        [DataMember]
        public string DisplayName { get; set; }

        [DataMember]
        public int? DepartmentId { get; set; }

        [DataMember]
        public string RoleName { get; set; }

        [DataMember]
        public string Culture { get; set; }

        [DataMember]
        public string ErrorMessage { get; set; }
    }
}
