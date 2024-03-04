//using CRM_V5_API.Models.Security;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Models.Menu;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using SoftronicServices;
using System;
using System.Data;
using System.Net;
using System.Text;
using System.Threading.Tasks;
namespace CRM_V5_API.Controllers.Security
{
    [Produces("application/json")]
    [Route("api/Menu")]

    public class MenuController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ValidateAntiForgeryTokenFilter _validateAntiForgeryTokenFilter;

        //private readonly IAntiforgery _antiforgery;
        public MenuController(IConfiguration configuration, ValidateAntiForgeryTokenFilter validateAntiForgeryTokenFilter)
        {
            _configuration = configuration;
            _validateAntiForgeryTokenFilter = validateAntiForgeryTokenFilter;

            //_antiforgery = antiforgery;

        }

        //[HttpGet("GetMenuDataThroughRedis")]
        //public async Task<ActionResult<List<clsRootMenu>>> GetMenuDataThroughRedis()
        //{
        //    try
        //    {
        //        var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //        string prefix = Utilities.GetPrefix(clientIP);

        //        DataTable dt = await GetMenu(prefix);
        //        if (dt != null && dt.Rows.Count != 0)
        //        {
        //            List<clsRootMenu> list = dt.AsEnumerable()
        //                .Where(row => IsNumeric(row["isRoot"]) && Convert.ToInt32(row["isRoot"]) == 1)
        //                .Select(drRootMenu => new clsRootMenu
        //                {
        //                    Text = drRootMenu["Description"].ToString(),
        //                    Value = drRootMenu["FormID"].ToString() + " root",
        //                    Child = AddChildMenuItems(Convert.ToString(drRootMenu["FormID"]), dt)
        //                })
        //                .Where(obj => obj.Text == "Favourites" || (obj.Child != null && !RemoveParent(obj)))
        //                .ToList();

        //            return Ok(list);
        //        }
        //        else
        //        {
        //            return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error in Code");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //Utilities.InsertErrorLog(ex.Message, ex.StackTrace, true);
        //        return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
        //    }
        //}





        //[HttpGet("GetMenuDataThroughRedis")]
        //public async Task<ActionResult<List<clsRootMenu>>> GetMenuDataThroughRedis()
        //{
        //    try
        //    {
        //        var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //        string prefix = Utilities.GetPrefix(clientIP);

        //        DataTable dt = await GetMenu(prefix);
        //        if (dt != null && dt.Rows.Count != 0)
        //        {
        //            List<clsRootMenu> list = new List<clsRootMenu>();

        //            DataTable rootMenuItems = dt.AsEnumerable()
        //            .Where(row => IsNumeric(row["isRoot"]) && Convert.ToInt32(row["isRoot"]) == 1)
        //        .CopyToDataTable();

        //            DataTable nonRootMenuItems = dt.AsEnumerable()
        //                .Where(row => IsNumeric(row["isRoot"]) && Convert.ToInt32(row["isRoot"]) == 0)
        //                .CopyToDataTable();



        //            foreach (DataRow drRootMenu in rootMenuItems.Rows)
        //            {
        //                var obj = new clsRootMenu
        //                {
        //                    Text = drRootMenu["Description"].ToString(),
        //                    Value = drRootMenu["FormID"].ToString() + " root",
        //                    Child = AddChildMenuItems(Convert.ToString(drRootMenu["FormID"]), nonRootMenuItems)
        //                };

        //                if (obj.Text == "Favourites" || (obj.Child != null && !RemoveParent(obj)))
        //                {
        //                    list.Add(obj);
        //                }

        //            }

        //            return Ok(list);
        //        }
        //        else
        //        {
        //            return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error in Code");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //Utilities.InsertErrorLog(ex.Message, ex.StackTrace, true);
        //        return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
        //    }
        //}





        [HttpGet("GetMenuDataThroughRedis")]
        public async Task<IActionResult> GetMenuDataThroughRedis()
        {
            try
            {
                var clientIP = Request.Headers["login"].FirstOrDefault();
                string prefix = Utilities.GetPrefix(clientIP);
                LoginComponent log = new LoginComponent(_configuration);

                DataTable dt = await GetMenu(prefix);

                if (dt != null && dt.Rows.Count != 0)
                {
                    List<clsRootMenu> list = new List<clsRootMenu>();

                    DataTable tblRootMenuItems = dt.AsEnumerable()
                    .Where(row =>
                    {
                        var isRootValue = row["isRoot"];
                        return isRootValue != null && int.TryParse(isRootValue.ToString(), out var isRoot) && isRoot == 1;
                    })
                    .CopyToDataTable();

                    DataTable tblNonRootMenuItems = dt.Clone(); // Clone the structure of the original DataTable

                    foreach (DataRow row in dt.AsEnumerable()
                        .Where(row =>
                        {
                            var isRootValue = row["isRoot"];
                            return isRootValue != null && int.TryParse(isRootValue.ToString(), out var isRoot) && isRoot == 0;
                        }))
                    {
                        tblNonRootMenuItems.ImportRow(row);
                    }

                    foreach (DataRow drRootMenu in tblRootMenuItems.Rows)
                    {
                        var obj = new clsRootMenu
                        {
                            Text = drRootMenu["Description"].ToString(),
                            Value = drRootMenu["FormID"].ToString() + " root",
                            child = AddChildMenuItems(drRootMenu["FormID"].ToString(), tblNonRootMenuItems)
                        };

                        //if (obj.Text == "Favourites" || (obj.Child != null))
                        //{
                        //    list.Add(obj);
                        //}


                        if (obj.Text == "Favourites" || (obj.child != null && !RemoveParent(obj)))
                        {
                            list.Add(obj);
                        }
                       // break;
                    }

                    // return new ObjectResult(list);

                    return Ok(list);
                }
                else
                {
                    return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error in Code");
                }
            }
            //catch (SpecificException ex)
            //{
            //    // Handle SpecificException
            //    return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            //}
            //catch (AnotherSpecificException ex)
            //{
            //    // Handle AnotherSpecificException
            //    return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            //}
            catch (Exception ex)
            {
                // Handle any other unexpected exceptions
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }
        [HttpGet("GetMenu")]
        private async Task<DataTable> GetMenu(string prefix)
        {
            try
            {
                var clientIP = Request.Headers["login"].FirstOrDefault();
                string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
                Utilities utilities = new Utilities(_configuration);
                string userId = utilities.GetUserid(prefix);



                string companyId = utilities.GetCompanyId(clientIP);
                
                
                //companyId = "1";


                string totalMenuChunks = await utilities.GetUserRightsInRedis($"{userId}{applicationId}{companyId}GenerateMenuTotalChunks");
                //string totalMenuChunks = await utilities.GetUserRightsInRedis($"{userId}PharmaCRMv2{companyId}GenerateMenuTotalChunks");

                if (!String.IsNullOrEmpty(totalMenuChunks))
                {
                    if (Convert.ToInt32(totalMenuChunks) != 1)
                    {
                        string getMenu = String.Empty;

                        for (int i = 1; i <= Convert.ToInt32(totalMenuChunks); i++)
                        {
                            string getMenuChunks = await utilities.GetUserRightsInRedis($"{userId}{applicationId}{companyId}{i}GenerateMenu");

                            //string getMenuChunks = await utilities.GetUserRightsInRedis($"{userId}PharmaCRMv2{companyId}{i}GenerateMenu");

                            if (!String.IsNullOrEmpty(getMenuChunks))
                            {
                                getMenuChunks = getMenuChunks.TrimStart('[');
                                getMenuChunks = getMenuChunks.TrimEnd(']');
                                getMenuChunks = getMenuChunks + ",";
                                getMenu = getMenu + getMenuChunks;
                            }
                        }

                        string formMenuItemsWithOutRights = await utilities.GetUserRightsInRedis($"{applicationId}{companyId}FormMenuItemsWithOutRights");

                        //string formMenuItemsWithOutRights = await utilities.GetUserRightsInRedis($"PharmaCRMv2{companyId}FormMenuItemsWithOutRights");

                        if (!String.IsNullOrEmpty(formMenuItemsWithOutRights))
                        {
                            formMenuItemsWithOutRights = formMenuItemsWithOutRights.TrimStart('[');
                            formMenuItemsWithOutRights = formMenuItemsWithOutRights.TrimEnd(']');
                            getMenu = getMenu + formMenuItemsWithOutRights;
                        }
                        else
                        {
                            LoginComponent logComp = new LoginComponent(_configuration);
                            DataTable dtMenu = logComp.GetFormMenuItemsWithOutRights(companyId);
                            string jsonResultGenerateMenu = JsonConvert.SerializeObject(dtMenu);

                            utilities.SetUserRightsInRedis("FormMenuItemsWithOutRights", jsonResultGenerateMenu, $"{applicationId}{companyId}");

                            //utilities.SetUserRightsInRedis("FormMenuItemsWithOutRights", jsonResultGenerateMenu, $"PharmaCRMv2{companyId}");

                            jsonResultGenerateMenu = jsonResultGenerateMenu.TrimStart('[');
                            jsonResultGenerateMenu = jsonResultGenerateMenu.TrimEnd(']');
                            getMenu = getMenu + jsonResultGenerateMenu;
                        }

                        getMenu = getMenu.TrimEnd(',');
                        DataTable dtGenerateMenu = (DataTable)JsonConvert.DeserializeObject($"[{getMenu}]", typeof(DataTable));
                        return dtGenerateMenu;
                    }
                    else
                    {
                        string getMenuChunks = await utilities.GetUserRightsInRedis($"{userId}{applicationId}{companyId}1GenerateMenu");
                        //string getMenuChunks = await utilities.GetUserRightsInRedis($"{userId}PharmaCRMv2{companyId}1GenerateMenu");
                        string formMenuItemsWithOutRights = await utilities.GetUserRightsInRedis($"{applicationId}{companyId}FormMenuItemsWithOutRights");
                        //string formMenuItemsWithOutRights = await utilities.GetUserRightsInRedis($"PharmaCRMv2{companyId}FormMenuItemsWithOutRights");

                        if (!String.IsNullOrEmpty(formMenuItemsWithOutRights) && formMenuItemsWithOutRights != "[]")
                        {
                            getMenuChunks = getMenuChunks + formMenuItemsWithOutRights;
                        }
                        else
                        {
                            LoginComponent logComp = new LoginComponent(_configuration);
                            DataTable dtMenu = logComp.GetFormMenuItemsWithOutRights(companyId);
                            string jsonResultGenerateMenu = JsonConvert.SerializeObject(dtMenu);
                            utilities.SetUserRightsInRedis("FormMenuItemsWithOutRights", jsonResultGenerateMenu, $"{applicationId}{companyId}");

                            //utilities.SetUserRightsInRedis("FormMenuItemsWithOutRights", jsonResultGenerateMenu, $"PharmaCRMv2{companyId}");

                            if (jsonResultGenerateMenu != "[]")
                            {
                                getMenuChunks = getMenuChunks + jsonResultGenerateMenu;
                            }
                        }

                        DataTable dtGenerateMenu = (DataTable)JsonConvert.DeserializeObject(getMenuChunks, typeof(DataTable));
                        return dtGenerateMenu;
                    }
                }
                else
                {
                    // Handle the case where totalMenuChunks is empty or null
                    // You can throw an appropriate exception or return a default DataTable
                    return new DataTable(); // Example: Return an empty DataTable
                }
            }
            //catch (SomeSpecificException ex)
            //{
            //    // Handle SomeSpecificException
            //    throw new Exception($"Error processing the menu data: {ex.Message}");
            //}
            //catch (AnotherSpecificException ex)
            //{
            //    // Handle AnotherSpecificException
            //    throw new Exception($"Error processing the menu data: {ex.Message}");
            //}
            catch (Exception ex)
            {
                // Handle any other unexpected exceptions
                throw new Exception($"Internal Server Error: {ex.Message}");
            }
        }
        bool IsNumeric(object value)
        {
            return int.TryParse(value.ToString(), out _);
        }

        //private List<clsChildMenu> AddChildMenuItems(string parentMenuItem, DataTable dtMenus)
        //{
        //    DataView dvChilds = dtMenus.DefaultView;
        //    dvChilds.RowFilter = $"ParentItem='{parentMenuItem}'";
        //    DataTable tblChilds = dvChilds.ToTable();

        //    if (tblChilds.Rows.Count > 0)
        //    {
        //        List<clsChildMenu> list = new List<clsChildMenu>();

        //        foreach (DataRow drChilds in tblChilds.Rows)
        //        {
        //            clsChildMenu obj = new clsChildMenu
        //            {
        //                Value = drChilds["FormID"].ToString(),
        //                NavigateUrl = drChilds["formpath"].ToString(),
        //                FormDescription = drChilds["FormDescription"].ToString()
        //            };

        //            // ... (populate other properties)

        //            obj.SubChild = AddSubChildMenuItems(obj.Value, dtMenus);

        //            list.Add(obj);
        //        }

        //        list = RemoveChid(list);
        //        return list;
        //    }
        //    else
        //    {
        //        return new List<clsChildMenu>();
        //    }
        //}








        private List<clsChildMenu> AddChildMenuItems(string parentMenuItem, DataTable dtMenus)
        {
            DataView dvChilds = null;
            DataTable tblChilds = null;
            List<clsChildMenu> list = new List<clsChildMenu>();
            clsChildMenu obj;

            bool childNode = false;
            bool isSeparator = false;
            string checkSeparator = "";

            dvChilds = dtMenus.DefaultView;
            dvChilds.RowFilter = $"ParentItem='{parentMenuItem}'";
            tblChilds = dvChilds.ToTable();

            if (tblChilds.Rows.Count > 0)
            {
                foreach (DataRow drChilds in tblChilds.Rows)
                {
                    childNode = false;

                    obj = new clsChildMenu
                    {
                        Value = drChilds["FormID"].ToString(),
                        NavigateUrl = drChilds["formpath"].ToString(),
                        formdescription = drChilds["FormDescription"].ToString()
                    };

                    if (drChilds["ISSEPARATOR"].ToString().ToUpper() == "TRUE")
                    {
                        obj.Text = "";
                        obj.ClsSep = "separator";
                    }
                    else
                    {
                        obj.Text = drChilds["Description"].ToString();
                        obj.ClsSep = "";
                    }

                    if (!string.IsNullOrEmpty(checkSeparator) && ((checkSeparator == obj.ClsSep) || (checkSeparator == "hiddenNode" && obj.ClsSep == "separator")))
                    {
                        obj.ClsSep = "hiddenNode";
                    }

                    if (!(obj.ClsSep == "hiddenNode"))
                    {
                        if (drChilds["isParent"].ToString().Equals("1") || drChilds["isParent"].ToString().ToUpper() == "TRUE")
                        {
                            childNode = true;
                            obj.subChild = AddSubChildMenuItems(obj.Value, dtMenus);
                            obj.Class = "has-sub hasChild child";
                        }
                        else
                        {
                            obj.Class = "child";
                        }
                    }
                    else
                    {
                        obj.Class = "hiddenNode";
                    }

                    if (childNode)
                    {
                        if (obj.subChild != null && !RemoveChild(obj))
                        {
                            list.Add(obj);
                        }
                    }
                    else
                    {
                        list.Add(obj);
                    }

                    checkSeparator = obj.ClsSep;
                }

                list = RemoveChid(list);
                return list;
            }
            else
            {
                return null;
            }
        }


        private void HandleSeparatorLogic(clsChildMenu obj, DataRow drChilds)
        {
            bool isSeparator = drChilds["ISSEPARATOR"].ToString().ToUpper() == "TRUE";

            obj.Text = isSeparator ? "" : drChilds["Description"].ToString();
            obj.ClsSep = isSeparator ? "separator" : "";

            string checkSeparator = "";

            if (!string.IsNullOrEmpty(checkSeparator) && ((checkSeparator == obj.ClsSep) || (checkSeparator == "hiddenNode" && obj.ClsSep == "separator")))
            {
                obj.ClsSep = "hiddenNode";
            }

            checkSeparator = obj.ClsSep;
        }


        private List<clsSubChildMenu> AddSubChildMenuItems(string _ParentMenuItem, DataTable _dtMenus)
        {
            DataView dvSubChilds = null;
            DataTable _TblSubChilds = null;
            List<clsSubChildMenu> list = new List<clsSubChildMenu>();
            clsSubChildMenu obj;

            bool childNode = false;
            bool isSeparator = false;
            string checkSeparator = "";

            dvSubChilds = _dtMenus.DefaultView;
            dvSubChilds.RowFilter = "ParentItem='" + _ParentMenuItem + "'";
            _TblSubChilds = dvSubChilds.ToTable();

            if (_TblSubChilds.Rows.Count > 0)
            {
                foreach (DataRow drSubChilds in _TblSubChilds.Rows)
                {
                    childNode = false;

                    obj = new clsSubChildMenu();
                    obj.Value = drSubChilds["FormID"].ToString();
                    obj.NavigateUrl = drSubChilds["formpath"].ToString();
                    obj.formdescription = drSubChilds["FormDescription"].ToString();

                    if (drSubChilds["ISSEPARATOR"].ToString().ToUpper().Equals("TRUE"))
                    {
                        obj.Text = "";
                        obj.CLSSEP = "separator";
                    }
                    else
                    {
                        obj.Text = drSubChilds["Description"].ToString();
                        obj.CLSSEP = "";
                    }

                    if (!string.IsNullOrEmpty(checkSeparator) && ((checkSeparator == obj.CLSSEP) || (checkSeparator == "hiddenNode" && obj.CLSSEP == "separator")))
                        obj.CLSSEP = "hiddenNode";

                    if (!(obj.CLSSEP == "hiddenNode"))
                    {
                        if (drSubChilds["isParent"].ToString().Equals("1") || drSubChilds["isParent"].ToString().ToUpper().Equals("TRUE"))
                        {
                            childNode = true;
                            obj.subSubChild = AddSubSubChildMenuItems(obj.Value, _dtMenus);
                            obj.Class = "has-sub hasChild child";
                        }
                        else
                            obj.Class = "child";
                    }
                    else
                        obj.Class = "hiddenNode";

                    if (childNode)
                    {
                        if (obj.subSubChild != null)
                        {
                            if (!RemoveSubChild(obj)) list.Add(obj);
                        }
                    }
                    else
                        list.Add(obj);

                    checkSeparator = obj.CLSSEP;
                }
                list = RemoveSubChid(list);
                return list;
            }
            else
                return null;
        }

        private List<clsSubSubChildMenu> AddSubSubChildMenuItems(string _ParentMenuItem, DataTable _dtMenus)
        {
            DataView dvChilds = null;
            DataTable _TblChilds = null;

            List<clsSubSubChildMenu> list = new List<clsSubSubChildMenu>();
            clsSubSubChildMenu obj;

            dvChilds = _dtMenus.DefaultView;
            dvChilds.RowFilter = "ParentItem='" + _ParentMenuItem + "'";// +" and isSeparator=0";
            _TblChilds = dvChilds.ToTable();

            if (_TblChilds.Rows.Count > 0)
            {
                foreach (DataRow drChilds in _TblChilds.Rows)
                {
                    obj = new clsSubSubChildMenu();
                    obj.Value = drChilds["FormID"].ToString();
                    obj.NavigateUrl = drChilds["formpath"].ToString();
                    obj.formdescription = drChilds["FormDescription"].ToString();
                    //obj.ImageUrl = _ParentMenuItem;

                    if (drChilds["ISSEPARATOR"].ToString().ToUpper().Equals("TRUE"))
                    {
                        obj.Text = "";
                        obj.CLSSEP = "separator";
                    }
                    else
                    {
                        obj.Text = drChilds["Description"].ToString();
                    }

                    list.Add(obj);
                }

                return list;
            }
            else
            {
                return null;
            }
        }
        private bool RemoveChild(clsChildMenu obj)
        {
            bool remove = true;

            foreach (clsSubChildMenu child in obj.subChild)
            {
                if (child.CLSSEP != "separator" && child.CLSSEP != "hiddenNode")
                {
                    remove = false;
                    break;  // Optimize to exit loop early if a non-removable child is found
                }
            }

            return remove;
        }


        private List<clsChildMenu> RemoveChid(List<clsChildMenu> list)
        {
            int count = list.Count;
            int i = 0;
            bool remove = false;
            string indexes = string.Empty;

            if (count > 0)
            {
                foreach (clsChildMenu lst in list)
                {
                    if (count - 1 > i && (list[i].ClsSep == "separator" || list[i].ClsSep == "hiddenNode") && list[i + 1].ClsSep != "")
                    {
                        indexes += i + ",";
                        remove = true;
                    }
                    i++;
                }

                if (remove)
                {
                    string indexValues = indexes.Substring(0, indexes.Length - 1);
                    string[] separator = { "," };
                    string[] array = indexValues.Split(separator, StringSplitOptions.RemoveEmptyEntries);

                    for (int k = array.Length - 1; k >= 0; k--)
                    {
                        list.RemoveAt(Convert.ToInt32(array[k]));
                    }
                }

                if (list.Count > 2 && list[0].ClsSep == "separator" && list[1].ClsSep == "")
                {
                    list.RemoveAt(0);
                }

                int checkListCount = list.Count;
                if (checkListCount > 0 && (list[checkListCount - 1].ClsSep == "separator" || list[checkListCount - 1].ClsSep == "hiddenNode"))
                {
                    list.RemoveAt(checkListCount - 1);
                }
            }

            return list;
        }


        private bool RemoveSubChild(clsSubChildMenu obj)
        {
            bool remove = true;

            foreach (clsSubSubChildMenu child in obj.subSubChild)
            {
                if (child.CLSSEP != "separator" && child.CLSSEP != "hiddenNode")
                {
                    remove = false;
                    break;  // Optimize to exit loop early if a non-removable child is found
                }
            }

            return remove;
        }
        private List<clsSubChildMenu> RemoveSubChid(List<clsSubChildMenu> list)
        {
            int count = list.Count;
            int i = 0;
            bool remove = false;
            string indexes = string.Empty;

            if (count > 0)
            {
                foreach (clsSubChildMenu lst in list)
                {
                    if (count - 1 > i && (list[i].CLSSEP == "separator" || list[i].CLSSEP == "hiddenNode") && list[i + 1].CLSSEP != "")
                    {
                        indexes += i + ",";
                        remove = true;
                    }
                    i++;
                }

                if (remove)
                {
                    string indexValues = indexes.Substring(0, indexes.Length - 1);
                    string[] separator = { "," };
                    string[] array = indexValues.Split(separator, StringSplitOptions.RemoveEmptyEntries);

                    for (int k = array.Length - 1; k >= 0; k--)
                    {
                        list.RemoveAt(Convert.ToInt32(array[k]));
                    }
                }

                if (list.Count > 2 && list[0].CLSSEP == "separator" && list[1].CLSSEP == "")
                {
                    list.RemoveAt(0);
                }

                int checkListCount = list.Count;
                if (checkListCount > 0 && (list[checkListCount - 1].CLSSEP == "separator" || list[checkListCount - 1].CLSSEP == "hiddenNode"))
                {
                    list.RemoveAt(checkListCount - 1);
                }
            }

            return list;
        }


        private bool RemoveParent(clsRootMenu obj)
        {
            bool remove = true;
            foreach (clsChildMenu child in obj.child)
            {
                if (child.ClsSep != "separator" && child.ClsSep != "hiddenNode")
                {
                    remove = false;
                }
            }
            return remove;
        }






        // If you have more levels, you can continue defining additional classes like clsSubSubChildMenu.







    }

}
