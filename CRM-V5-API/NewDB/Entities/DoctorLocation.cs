using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_V5_API.NewDB.Entities
{
    [Table("das_doctorlocation", Schema = "public")]
    public class DoctorLocation
    {
        [Key]
        [Column("locationid")]
        public int LocationId { get; set; }

        [Column("doctorid")]
        public int? DoctorId { get; set; } // Foreign Key

        [Column("compcode")]
        public string? CompCode { get; set; }

        [Column("cityid")]
        public string? CityId { get; set; }

        [Column("brickid")]
        public string? BrickId { get; set; }

        [Column("address")]
        public string? Address { get; set; }

        [Column("longitude")]
        public string? Longitude { get; set; }

        [Column("latitute")]
        public string? Latitude { get; set; }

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