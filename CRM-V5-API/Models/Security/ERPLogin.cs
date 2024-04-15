namespace CRM_V5_API.Models.Security
{
    
    //
    public class ERPLogin
    {
        public string FormUri { get; set; }
        public string CompID { get; set; }
        public string password { get; set; }
        public string CompName { get; set; }
        public string USERIDCODE { get; set; }
        public string USERID { get; set; }
        public string CompetitorAllowed { get; set; }
        public string UserCulture { get; set; }

        public string App { get; set; }
    }
    public class others
    {
        public string UserSelectedCulture { get; set; }
    }
}
