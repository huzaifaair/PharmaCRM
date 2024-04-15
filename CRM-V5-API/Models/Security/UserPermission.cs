using SoftronicServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace CRM_V5_API.Models.Security
{
    public class UserPermission
    {
        private readonly IConfiguration _configuration;

        public UserPermission(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        public string CheckSessionTimeOut(string _Key)
        {
            string _res = "";
            Utilities utilities = new Utilities(_configuration);
            try
            {
                if (_Key != null)
                {
                    //var _Key = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                    _Key = Utilities.GetPrefix(_Key);
                    _res = utilities.GetKeyInRedis(_Key + "SessionTimeOut", _configuration);
                    string _KeepMeSigin = utilities.GetKeyInRedis(_Key + "KeepMeSignin", _configuration);
                    string UserId = utilities.GetUserid(_Key);

                    if (String.IsNullOrEmpty(_KeepMeSigin))
                    {
                        if (String.IsNullOrEmpty(_res))
                        {
                            _res = "SessionTimeOut";
                        }
                        else
                        {
                            _res = String.Empty;
                            utilities.SetSessionTimeOut(_Key);
                        }

                        if (utilities.GetUserRightInRedis(UserId + "ChangePassword").ToString().ToLower() == "y")
                        {
                            _res = "SessionTimeOut";
                        }
                    }
                    else
                    {
                        _res = String.Empty;
                        utilities.SetSessionTimeOut(_Key);
                    }
                }
                //_logger.LogInformation("CheckSessionTimeOut executed successfully.");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

            }

            return _res;
        }
        //public bool CanInsert(string formId, string headerTokenKey)
        //{
        //    bool canInsert = false;

        //    try
        //    {
        //        string prefix = Utilities.GetPrefix(headerTokenKey);

        //        // Assuming LoginComponent is injected into your class
        //        // If not, you need to register it in the DI container and inject it
        //        LoginComponent lComp = new LoginComponent(_configuration);

        //        canInsert = lComp.CheckPermission(formId, "CanView", prefix, headerTokenKey) &&
        //                    lComp.CheckPermission(formId, "CanInsert", prefix, headerTokenKey);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle the exception (log, return default value, etc.)
        //        canInsert = false;
        //    }

        //    return canInsert;
        //}

        public bool CanEdit(string formId, string headerTokenKey)
        {
            bool canEdit = false;

            try
            {
                string prefix = Utilities.GetPrefix(headerTokenKey);

                // Assuming LoginComponent is injected into your class
                // If not, you need to register it in the DI container and inject it
                LoginComponent lComp = new LoginComponent(_configuration);

                canEdit = lComp.CheckPermission(formId, "CanView", prefix, headerTokenKey) &&
                          lComp.CheckPermission(formId, "CanEdit", prefix, headerTokenKey);
            }
            catch (Exception ex)
            {
                // Handle the exception (log, return default value, etc.)
                canEdit = false;
            }

            return canEdit;
        }

        public bool CanView(string formId, string headerTokenKey)
        {
            bool canView = false;

            try
            {
                string prefix = Utilities.GetPrefix(headerTokenKey);

                // Assuming LoginComponent is injected into your class
                // If not, you need to register it in the DI container and inject it
                LoginComponent lComp = new LoginComponent(_configuration);

                canView = lComp.CheckPermission(formId, "CanView", prefix, headerTokenKey);
            }
            catch (Exception ex)
            {
                // Handle the exception (log, return default value, etc.)
                canView = false;
            }

            return canView;
        }

        public bool CanInsert(string FormId, string HeaderTokenKey)
        {
            bool CanInsert = false;

            try
            {
                string _prefix = Utilities.GetPrefix(HeaderTokenKey);
                LoginComponent LComp = new LoginComponent(_configuration);
                CanInsert = LComp.CheckPermission(FormId, "CanView", _prefix, HeaderTokenKey) && LComp.CheckPermission(FormId, "CanInsert", _prefix, HeaderTokenKey);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
            }

            return CanInsert;
        }
        public bool CanDelete(string FormId, string HeaderTokenKey)
        {
            bool CanDelete = false;

            try
            {
                string _prefix = Utilities.GetPrefix(HeaderTokenKey);
                LoginComponent LComp = new LoginComponent(_configuration);
                CanDelete = LComp.CheckPermission(FormId, "CanDelete", _prefix, HeaderTokenKey) && LComp.CheckPermission(FormId, "CanInsert", _prefix, HeaderTokenKey);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
            }

            return CanDelete;
        }

        




    }


}
