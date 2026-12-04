using BH_Admin.Models.Api;

namespace BH_Admin.Models.ViewModels
{
    public class AdminHomeViewModel
    {
        public SessionUser Admin { get; set; } = new();
        public List<RegisteredUserItem> Users { get; set; } = new();
        public string? SelectedEmployeeCode { get; set; }
        public UserDetailItem? SelectedUser { get; set; }
        public string? Message { get; set; }
        public bool IsError { get; set; }
    }

    public class MenuAccessViewModel
    {
        public SessionUser Admin { get; set; } = new();
        public string TargetEmployeeId { get; set; } = string.Empty;
        public string TargetEmployeeCode { get; set; } = string.Empty;
        public string TargetUsername { get; set; } = string.Empty;
        public string TargetTitle { get; set; } = string.Empty;

        /// <summary>apps | modules | menus</summary>
        public string Step { get; set; } = "apps";

        public string SelectedAppId { get; set; } = string.Empty;
        public string SelectedAppName { get; set; } = string.Empty;
        public string SelectedModuleId { get; set; } = string.Empty;
        public string SelectedModuleName { get; set; } = string.Empty;

        public List<AppTypeItem> Apps { get; set; } = new();
        public List<AppTypeItem> Modules { get; set; } = new();
        public List<MenuItemDto> Menus { get; set; } = new();

        public string? Message { get; set; }
        public bool IsError { get; set; }
    }

    public class AdminActionRequest
    {
        public string Code { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string UserType { get; set; } = "EMPLOYEE";
        public string ActionOf { get; set; } = string.Empty;
    }
}
