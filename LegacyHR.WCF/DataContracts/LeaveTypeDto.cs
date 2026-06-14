using System.Runtime.Serialization;

namespace LegacyHR.WCF.DataContracts
{
    [DataContract]
    public class LeaveTypeDto
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public int MaxDaysPerYear { get; set; }

        [DataMember]
        public bool RequiresApproval { get; set; }
    }
}
