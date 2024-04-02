using CRM_V5_API.Models.Product;
using static CRM_V5_API.Models.Project.ProjectComponent;
using System.Net;
using CRM_V5_API.Models.MedicalStore;

namespace CRM_V5_API.Models.Project
{
    public class DASCreationForWeb
    {
        public string TerritoryId { get; set; }
        public string SPO_Name { get; set; }
        public CustomerDetail CustomerDetail { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime LastClosingMonth { get; set; }
        public DateTime TrackingRequest { get; set; }
        public int Duration { get; set; }
        public string AcademicSpeciality { get; set; }
        public decimal HonorariumAmount { get; set; }
        public string Beneficiary { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string TitleOfAccount { get; set; }
        public int ProjectStatusId { get; set; }
        public int ProjectId { get; set; }
        public List<ProjectMedicalStore> MedicalStores { get; set; }
        public List<ProjectProduct> Products { get; set; }
        public List<ProjectTeam> Teams { get; set; }
        public DateTime RequestCreatedOn { get; set; }
        public int ProjectStatus { get; set; }      
        public string CreatedBy { get; set; }
    }
}
