using System;
using System.Collections.Generic;
using System.Data;

namespace CRM_V5_API.Models.Lookup
{
    public class clsLookUp
    {

        public int EmpId { get; set; }
        public string? EmpCode { get; set; }
        public string? EmpName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public string? DOB { get; set; }
        public string? DivisionName { get; set; }
        public string? MainDepartment { get; set; }
        public string? Department { get; set; }
        public string? PayrollGroup { get; set; }
        public string? Designation { get; set; }
        public string? JobGroup { get; set; }
        public string? EmployeeCategory { get; set; }
        public string? EmployeeType { get; set; }
        public string? Location { get; set; }
        public string? Region { get; set; }
        public string? EmployeeStatus { get; set; }
        public string? CompanyId { get; set; }
        public string? Active { get; set; }
        public string? Team { get; set; }
        public string? SubTeam { get; set; }
        public string? search { get; set; }
        public string? fieldName { get; set; }
        public string? hideColumn { get; set; }
        public ObjWhrClause? WhereClauseSearchBar { get; set; }
        public formFilterObj[]? FormFilter { get; set; }
        public reportFilterObj[]? ReportFilter { get; set; }
    }
    public class formFilterObj
    {
       public string? id { get; set; }
        public string? itemName { get; set; }
    }
    public class ObjWhrClause
    {
        public string? CompanyId { get; set; }
        public string? Active { get; set; }
        public string? EmpId { get; set; }
    }
    public class reportFilterObj
    {
        public string? id { get; set; }
        public string? itemName { get; set; }
    }
}