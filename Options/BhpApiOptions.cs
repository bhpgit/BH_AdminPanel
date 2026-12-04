namespace BH_Admin.Options
{
    public class BhpApiOptions
    {
        public const string SectionName = "BhpApi";

        public string BaseUrl { get; set; } = "http://172.16.0.193:8093";
        public string LoginPlatform { get; set; } = "Android";
        public string AppVersion { get; set; } = "1.0";
        public string DefaultFcmToken { get; set; } = "131223";
        public string UserType { get; set; } = "EMPLOYEE";
        public string UserRole { get; set; } = "ADMIN";
    }
}
