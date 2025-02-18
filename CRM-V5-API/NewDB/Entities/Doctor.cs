using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_V5_API.NewDB.Entities
{
    [Table("das_doctor", Schema = "public")]
    public class Doctor
    {
        [Key]
        [Column("doctorid")]
        public int DoctorId { get; set; }

        [Column("compcode")]
        public string? CompCode { get; set; }

        [Column("code")]
        public string? Code { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("qid")]
        public int? Qid { get; set; }

        [Column("pmdcno")]
        public string? PmdcNo { get; set; }

        [Column("did")]
        public int? Did { get; set; }

        [Column("sid")]
        public int? Sid { get; set; }

        [Column("classification")]
        public string? Classification { get; set; }

        [Column("cell1")]
        public string? Cell1 { get; set; }

        [Column("cell2")]
        public string? Cell2 { get; set; }

        [Column("cell3")]
        public string? Cell3 { get; set; }

        [Column("userid")]
        public string? UserId { get; set; }

        [Column("applicationid")]
        public string? ApplicationId { get; set; }

        [Column("formid")]
        public string? FormId { get; set; }

        [Column("userempid")]
        public int? UserEmpId { get; set; }

        [Column("userempname")]
        public string? UserEmpName { get; set; }

        [Column("userempcode")]
        public string? UserEmpCode { get; set; }

        [Column("entterminal")]
        public string? EntTerminal { get; set; }

        [Column("entterminalip")]
        public string? EntTerminalIp { get; set; }

        [Column("entoperation")]
        public string? EntOperation { get; set; }

        [Column("entdate")]
        public DateTime?
            EntDate { get; set; }

        [Column("cnic")]
        public string? Cnic { get; set; }

        [Column("enlisteddate")]
        public DateTime? EnlistedDate { get; set; }

        [Column("cid")]
        public int? Cid { get; set; }
        [Column("frequency")] 

        public int? frequency { get; set; }
        public ICollection<DoctorAttachment?> DoctorAttachments { get; set; } = new List<DoctorAttachment>();

    }
}