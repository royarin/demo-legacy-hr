using System;
using System.Runtime.Serialization;

namespace LegacyHR.WCF.DataContracts
{
    [DataContract]
    public class LeaveRequestDto
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public int EmployeeId { get; set; }

        [DataMember]
        public int LeaveTypeId { get; set; }

        [DataMember]
        public DateTime StartDate { get; set; }

        [DataMember]
        public DateTime EndDate { get; set; }

        [DataMember]
        public int Days { get; set; }

        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public string Reason { get; set; }

        [DataMember]
        public int? ApprovedById { get; set; }

        [DataMember]
        public DateTime? ApprovedAt { get; set; }

        [DataMember]
        public DateTime CreatedAt { get; set; }

        [DataMember]
        public byte[] AttachmentData { get; set; }

        [DataMember]
        public string EmployeeName { get; set; }

        [DataMember]
        public string DepartmentName { get; set; }

        [DataMember]
        public string LeaveTypeName { get; set; }

        [DataMember]
        public string ApprovedByName { get; set; }
    }
}
