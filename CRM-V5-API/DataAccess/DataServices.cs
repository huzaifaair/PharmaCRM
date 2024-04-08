using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SoftronicServices
{
    /// <summary>
    /// Summary description for DataServices
    /// </summary>
    public class DataServices
    {
        private string ConString = string.Empty;
        private string ConStringJobPortal = string.Empty;

        private readonly IConfiguration _configuration;

        public string ConStringProperty
        {
            get { return ConString; }
            set { ConString = value; }
        }

        public string ConStringJobPortalProperty
        {
            get { return ConStringJobPortal; }
            set { ConStringJobPortal = value; }
        }

        public DataServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void BeginProcess(string connectionString)
        {
            ConString = connectionString;
        }

        public string ExecuteStatementForSecurity(string commandStatement,
            ref object returnObject,
            int returnType)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);

            string _ConStringSecurity = _configuration.GetConnectionString("SecurityConnectionString");
            objDataProcess.Initialize(_ConStringSecurity, ref objErrorHandler);

            switch (returnType)
            {
                case 1:
                    returnObject = objDataProcess.ExecuteScalarValue(commandStatement, ref objErrorHandler);
                    break;
                case 2:
                    returnObject = objDataProcess.ExecuteStatement(commandStatement, ref objErrorHandler);
                    break;
            }

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }
        public string GetDataWithClauseDS(string strQuery, ref DataSet dataset)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            objDataProcess.Initialize(ConString, ref objErrorHandler);

            dataset.Tables.Add(objDataProcess.GetRecordsDT(strQuery, ref objErrorHandler));

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }
        public string GetDataWithClauseSecurityDS(string strQuery, ref DataSet dataset)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            ConString= _configuration.GetConnectionString("SecurityConnectionString");
            objDataProcess.Initialize(ConString, ref objErrorHandler);

            dataset.Tables.Add(objDataProcess.GetRecordsDT(strQuery, ref objErrorHandler));

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }




        public string GetDataWithClause(bool EnforceConstraints, string columnNames, string tableName, string whereClause, ref DataSet dataset)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            objDataProcess.Initialize(ConString, ref objErrorHandler);

            dataset = objDataProcess.GetRecords(EnforceConstraints, columnNames, tableName, whereClause, ref objErrorHandler);

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }


        public string GetDataWithClause(string columnNames, string tableName, string whereClause, ref DataSet dataset)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            objDataProcess.Initialize(ConString, ref objErrorHandler);

            dataset = objDataProcess.GetRecords(columnNames, tableName, whereClause, ref objErrorHandler);

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }
        public string GetDataWithClauseApplicationDB(string columnNames, string tableName, string whereClause, ref DataSet dataset)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            ConString = _configuration.GetConnectionString("ConnectionString");
            objDataProcess.Initialize(ConString, ref objErrorHandler);
            
            dataset = objDataProcess.GetRecords(columnNames, tableName, whereClause, ref objErrorHandler);

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }


        public string ExecuteReader(string commandStatement, ref DataSet dataset)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            //ConString=_configuration.GetConnectionString("SecurityConnectionString");

            objDataProcess.Initialize(ConString, ref objErrorHandler);

            DataTable datatable = objDataProcess.ExecuteDataReader(commandStatement, ref objErrorHandler);

            if (objErrorHandler.ErrorOccurred)
            {
                return objErrorHandler.ErrorMessage;
            }
            else
            {
                dataset.Tables.Add(datatable);
                return "successful";
            }
        }
        public string ExecuteSecurityReader(string commandStatement, ref DataSet dataset)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            ConString = _configuration.GetConnectionString("SecurityConnectionString");

            objDataProcess.Initialize(ConString, ref objErrorHandler);

            DataTable datatable = objDataProcess.ExecuteDataReader(commandStatement, ref objErrorHandler);

            if (objErrorHandler.ErrorOccurred)
            {
                return objErrorHandler.ErrorMessage;
            }
            else
            {
                dataset.Tables.Add(datatable);
                return "successful";
            }
        }


        public string ExecuteStatement(string commandStatement,
            ref object returnObject,
            int returnType)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);

            objDataProcess.Initialize(ConString, ref objErrorHandler);

            switch (returnType)
            {
                case 1:
                    returnObject = objDataProcess.ExecuteScalarValue(commandStatement, ref objErrorHandler);
                    break;
                case 2:
                    returnObject = objDataProcess.ExecuteStatement(commandStatement, ref objErrorHandler);
                    break;
            }

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }
        public string ExecuteSecurityStatement(string commandStatement,
            ref object returnObject,
            int returnType)
        {
            ErrorHandler objErrorHandler = new ErrorHandler();
            DataProcess objDataProcess = new DataProcess(_configuration);
            ConString= _configuration.GetConnectionString("SecurityConnectionString");
            objDataProcess.Initialize(ConString, ref objErrorHandler);

            switch (returnType)
            {
                case 1:
                    returnObject = objDataProcess.ExecuteScalarValue(commandStatement, ref objErrorHandler);
                    break;
                case 2:
                    returnObject = objDataProcess.ExecuteStatement(commandStatement, ref objErrorHandler);
                    break;
            }

            if (objErrorHandler.ErrorOccurred)
                return objErrorHandler.ErrorMessage;
            else
                return "successful";
        }
    }
}
