using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Softronic.ERP.DbCommon;
using System.ComponentModel.DataAnnotations;
namespace CRM_V5_API.Models.Modules.Setup
{
    public class Product
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public int Quantity { get; set; }

    }
}
