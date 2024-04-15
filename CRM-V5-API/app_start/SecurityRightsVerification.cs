using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using System.Net;
using CRM_V5_API.Models.Security;
using Microsoft.Extensions.Primitives;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace CRM_V5_API.App_Start
{
    public class CheckSecurityRightsAttribute : TypeFilterAttribute
    {
        public CheckSecurityRightsAttribute(string formId, Rights rightsType)
            : base(typeof(CheckSecurityRightsFilter))
        {
            Arguments = new object[] { formId, rightsType };
        }
    }

    public class CheckSecurityRightsFilter : IAuthorizationFilter
    {
        private readonly string _formIdParamName;
        private readonly Rights _rightsType;
        private readonly IConfiguration _configuration;
        private readonly IAntiforgery _antiforgery;
        private readonly ILogger<CheckSecurityRightsFilter> _logger;

        public CheckSecurityRightsFilter(
            string formIdParamName,
            Rights rightsType,
            IConfiguration configuration,
            IAntiforgery antiforgery,
            ILogger<CheckSecurityRightsFilter> logger)
        {
            _formIdParamName = formIdParamName;
            _rightsType = rightsType;
            _configuration = configuration;
            _antiforgery = antiforgery;
            _logger = logger;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var formId = _formIdParamName.ToString();
            //var formId = "regionmanagementregionsandsmallocation";
            var rightsParam = _rightsType.ToString();
            Rights rightsType = Rights.View;

            if (Enum.TryParse<Rights>(rightsParam, out var tempRights))
            {
                rightsType = tempRights;
            }

            var security = new UserPermission(_configuration);
            var clientId = context.HttpContext.Request.Headers["login"];

           // if (!ValidateAntiForgeryToken(context.HttpContext))
           // {
                // As discussed with AB, commenting the line below, as it was causing unauthorized error.
                // AntiForgeryToken validation failed, and clientID will be NULL, hence forms will show an unauthorized error.
                // clientId = null;
           // }

            if (!string.IsNullOrEmpty(clientId))
            {
                var utilities = new Utilities(_configuration);
                var isTimeout = utilities.CheckSessionTimeOut(clientId);

                if (isTimeout == "SessionTimeOut")
                {
                    SetResponse(context, "SessionTimeOut", false);
                    return;
                }
            }

            bool allow = false;
            string msgCode = string.Empty;

            if (!StringValues.IsNullOrEmpty(clientId))
            {
                switch (rightsType)
                {
                    case Rights.View:
                        allow = security.CanView(formId, clientId);
                        msgCode = "msgCannotView";
                        break;
                    case Rights.Insert:
                        allow = security.CanInsert(formId, clientId);
                        msgCode = "msgCannotInsert";
                        break;
                    case Rights.Delete:
                        allow = security.CanDelete(formId, clientId);
                        msgCode = "msgCannotDelete";
                        break;
                    case Rights.Edit:
                        allow = security.CanEdit(formId, clientId);
                        msgCode = "msgCannotEdit";
                        break;
                    //case Rights.Processed:
                    //    allow = security.CanProcessed(formId, clientId);
                    //    msgCode = "msgCannotProcessed";
                    //    break;
                        //case Rights.ViewReport:
                        //    allow = security.CanViewReport(formId, clientId);
                        //    msgCode = "msgCannotViewReport";
                        //    break;
                }
            }
            else
            {
                msgCode = "msgUnAuthorizedAccess";
            }

            SetResponse(context, msgCode, allow);
        }

        private void AllowAccess(AuthorizationFilterContext context, bool allow, string msgCode)
        {
            if (!allow)
            {
                SetResponse(context, msgCode, false);
            }
        }

        private void SetResponse(AuthorizationFilterContext context, string validationCode, bool allow)
        {
            if (!allow)
            {
                var vr = new ValidationStatus { ValidationCode = validationCode };
                var lstValidationResult = new List<ValidationStatus> { vr };
                var result = new JsonResult(lstValidationResult)
                {
                    StatusCode = (int)HttpStatusCode.Unauthorized
                };

                context.Result = result;
            }
        }

        public bool ValidateAntiForgeryToken(HttpContext httpContext)
        {
            try
            {
                var tokens = _antiforgery.GetAndStoreTokens(httpContext);
                _antiforgery.ValidateRequestAsync(httpContext).GetAwaiter().GetResult();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AntiForgeryToken validation failed.");
                return false;
            }
        }
    }

    public enum Rights
    {
        View,
        Insert,
        Delete,
        Edit,
        Processed,
        ViewReport
    }
}
