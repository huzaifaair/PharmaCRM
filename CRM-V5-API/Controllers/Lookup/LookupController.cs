using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoftronicServices;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using Microsoft.Extensions.Logging;

namespace CRM_V5_API.Controllers.Lookup
{
    //[Produces("application/json")]
    //[Route("api/controller")]


    public class LookupController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        

        public LookupController(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            
        }

        private ActionResult<List<object>> ToJson(dynamic obj)
        {
            return Ok(obj);
        }


        public List<object> GetLookupQuery(string wc, string tableName, params string[] columnName)
        {
            try
            {
                DataSet ds = new DataSet();
                List<object> list = new List<object>();
                string addColumn = "";

                if (columnName.Length > 0)
                {
                    foreach (string col in columnName)
                    {
                        if (columnName[columnName.Length - 1] == col)
                            addColumn += col;
                        else
                            addColumn += col + ",";
                    }
                   DataServices _dataservice = new DataServices(_configuration);
                   _dataservice.BeginProcess(GetConnectionString());
                   _dataservice.GetDataWithClause("" + addColumn + "", "" + tableName + "", "" + wc + "", ref ds);

                    if (!(ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0))
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            Dictionary<String, Object> dd = new Dictionary<string, object>();
                            foreach (string col in columnName)
                            {
                                dd.Add(col, dr[col]);
                            }
                            list.Add(dd);
                        }
                        return list;
                    }
                    else
                    {
                        return list;
                    }
                }
                else
                {
                    return list;
                }
            }
            catch (Exception ex)
            {
                
                throw;  // Re-throw the exception after logging
            }
        }

        public List<object> GetSearchQuery(string Search, string FieldName, string whereClauseSearchBar, string tableName, string hideColumn, params string[] columnName)
        {
            DataSet ds = new DataSet();
            List<object> list = new List<object>();
            string addColumn = "";

            if (!string.IsNullOrEmpty(Search) && FieldName != "0")
            {
                whereClauseSearchBar += $" and ({FieldName} Like N'%{Search}%')";
            }
            else
            {
                StringBuilder likeAllColumns = new StringBuilder();
                var hideColumns = hideColumn.Trim().Split(',');
                var finalColumnName = columnName.Except(hideColumns);
                foreach (string column in finalColumnName)
                {
                    likeAllColumns.Append($" or {column} Like N'%{Search}%'");
                }
                whereClauseSearchBar += $" and ({likeAllColumns.ToString().Remove(0, 3)})";
            }

            if (columnName.Length > 0)
            {
                addColumn = string.Join(",", columnName);
                DataServices _dataservice = new DataServices(_configuration);
                _dataservice.BeginProcess(GetConnectionString());
                _dataservice.GetDataWithClause(addColumn,
                    tableName,
                    whereClauseSearchBar,
                    ref ds);

                if (!(ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0))
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Dictionary<string, object> dd = new Dictionary<string, object>();
                        foreach (string col in columnName)
                        {
                            dd.Add(col, dr[col]);
                        }
                        list.Add(dd);
                    }
                    return list;
                }
                else
                {
                    return list;
                }
            }
            else
            {
                return list;
            }
        }
        public List<object> GetSearchQuery(bool enforceConstraints, string search, string fieldName, string whereClauseSearchBar, string tableName, string hideColumn, params string[] columnName)
        {
            DataSet ds = new DataSet();
            List<object> list = new List<object>();
            string addColumn = "";

            if (!string.IsNullOrEmpty(search) && fieldName != "0")
            {
                whereClauseSearchBar += $" and ({fieldName} Like N'%{search}%')";
            }
            else
            {
                StringBuilder likeAllColumns = new StringBuilder();
                var hideColumns = hideColumn.Trim().Split(',');
                var finalColumnName = columnName.Except(hideColumns);
                foreach (string column in finalColumnName)
                {
                    likeAllColumns.Append($" or {column} Like N'%{search}%'");
                }
                whereClauseSearchBar += $" and ({likeAllColumns.ToString().Remove(0, 3)})";
            }

            if (columnName.Length > 0)
            {
                addColumn = string.Join(",", columnName);
                DataServices _dataservice = new DataServices(_configuration);
                _dataservice.BeginProcess(GetConnectionString());
                _dataservice.GetDataWithClause(enforceConstraints, addColumn, tableName, whereClauseSearchBar, ref ds);

                if (!(ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0))
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Dictionary<string, object> dd = new Dictionary<string, object>();
                        foreach (string col in columnName)
                        {
                            dd.Add(col, dr[col]);
                        }
                        list.Add(dd);
                    }
                    return list;
                }
                else
                {
                    return list;
                }
            }
            else
            {
                return list;
            }
        }

        public List<object> GetSearchCountry(string search, string whereClauseSearchBar, string tableName, params string[] columnName)
        {
            DataSet ds = new DataSet();
            List<object> list = new List<object>();
            string addColumn = "";

            if (!string.IsNullOrEmpty(search))
            {
                StringBuilder likeAllColumns = new StringBuilder();
                for (int index = 0; index < columnName.Length; index++)
                {
                    if (index == 0)
                        likeAllColumns.Append($"{columnName[index]} Like N'%{search}%'");
                    else
                        likeAllColumns.Append($" or {columnName[index]} Like N'%{search}%'");

                }
                whereClauseSearchBar += $" and ({likeAllColumns.ToString()})";
            }

            if (columnName.Length > 0)
            {
                addColumn = string.Join(",", columnName);
                DataServices _dataservice = new DataServices(_configuration);
                _dataservice.GetDataWithClause(addColumn, tableName, whereClauseSearchBar, ref ds);

                if (!(ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0))
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Dictionary<string, object> dd = new Dictionary<string, object>();
                        foreach (string col in columnName)
                        {
                            dd.Add(col, dr[col]);
                        }
                        list.Add(dd);
                    }
                    return list;
                }
                else
                {
                    return list;
                }
            }
            else
            {
                return list;
            }
        }



        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("ConnectionString");
        }



    }
}
