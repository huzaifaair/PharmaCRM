using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CRM_V5_API.Models.Modules.Setup
{
    public class IDNameDataModel
    {
        public string? id { get; set; }
        public string? name { get; set; }
    }

    public class IDNameDataModelMS
    {
        public string? id { get; set; }
        public string? itemName { get; set; }
    }

    public class IDNameDataModelRole
    {
        public string? id { get; set; }
        public string? teamId { get; set; }

        public string? itemName { get; set; }
    }
    public class IDNameEmailPolicyModel
    {
        public string? id { get; set; }
        public string? itemName { get; set; }
    }

    public class APIResponse
    {
        public string? Message { get; set; }
        public bool IsValid { get; set; }
        public int StatusCode { get; set; }
        
    }
}