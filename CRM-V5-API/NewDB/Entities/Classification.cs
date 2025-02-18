    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace CRM_V5_API.NewDB.Entities
    {
        [Table("das_classification", Schema = "public")]
        public class Classification
        {
            [Key]
            [Column("cid")]
            public int Cid { get; set; }

            [Column("compcode")]
            public string? CompCode { get; set; }

            [Column("code")]
            public string? Code { get; set; }

            [Column("name")]
            public string? Name { get; set; }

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
            public DateTime? EntDate { get; set; }
        }
    }