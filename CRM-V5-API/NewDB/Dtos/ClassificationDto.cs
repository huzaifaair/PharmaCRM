using System;

namespace CRM_V5_API.NewDB.Dtos
{
    public class ClassificationDto
    {
        public int Cid { get; set; }
        public string? CompCode { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? UserId { get; set; }
        public string? ApplicationId { get; set; }
        public string? FormId { get; set; }
        public int? UserEmpId { get; set; }
        public string? UserEmpName { get; set; }
        public string? UserEmpCode { get; set; }
        public string? EntTerminal { get; set; }
        public string? EntTerminalIp { get; set; }
        public string? EntOperation { get; set; }
        public DateTime? EntDate { get; set; }
    }
}
