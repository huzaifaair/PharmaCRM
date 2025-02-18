using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_V5_API.NewDB.Entities
{
    [Table("doctor_attachments", Schema = "public")]
    public class DoctorAttachment
    {
        [Key]
        [Column("attachmentid")]
        public int AttachmentId { get; set; }

        [Column("doctorid")]
        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }  // Navigation Property

        [Column("filename")]
        public string FileName { get; set; }

        [Column("filepath")]
        public string FilePath { get; set; }

        [Column("attachment_type")]
        public string AttachmentType { get; set; } // "BusinessCard" or "ClinicCard"

        [Column("uploadeddate")]
        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
    }
}
