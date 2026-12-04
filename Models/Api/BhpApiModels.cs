using Newtonsoft.Json;

namespace BH_Admin.Models.Api
{
    public class LoginRequest
    {
        [JsonProperty("emailid")]
        public string EmailId { get; set; } = string.Empty;

        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;

        [JsonProperty("platform")]
        public string Platform { get; set; } = "Android";

        [JsonProperty("fcmtoken")]
        public string FcmToken { get; set; } = string.Empty;

        [JsonProperty("appversion")]
        public string AppVersion { get; set; } = "1.0";
    }

    public class LoginResponseItem
    {
        [JsonProperty("employeeid")]
        public long EmployeeId { get; set; }

        [JsonProperty("employeeCode")]
        public string EmployeeCode { get; set; } = string.Empty;

        [JsonProperty("employeename")]
        public string EmployeeName { get; set; } = string.Empty;

        [JsonProperty("departmentName")]
        public string DepartmentName { get; set; } = string.Empty;

        [JsonProperty("designation")]
        public string Designation { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("fbuid")]
        public string? FbUid { get; set; }

        [JsonProperty("jwttoken")]
        public string JwtToken { get; set; } = string.Empty;

        [JsonProperty("vercode")]
        public int? VerCode { get; set; }

        [JsonProperty("vername")]
        public string? VerName { get; set; }

        [JsonProperty("msglevel")]
        public string? MsgLevel { get; set; }

        [JsonProperty("roledesc")]
        public string RoleDesc { get; set; } = string.Empty;
    }

    public class RegisteredUserItem
    {
        [JsonProperty("employeeid")]
        public string EmployeeId { get; set; } = string.Empty;

        [JsonProperty("employeecode")]
        public string EmployeeCode { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("usertitle")]
        public string UserTitle { get; set; } = string.Empty;

        /// <summary>Department from registered-users API (<c>dept</c>).</summary>
        [JsonProperty("dept")]
        public string Dept { get; set; } = string.Empty;

        /// <summary>Alternate department field some API payloads use.</summary>
        [JsonProperty("departmentname")]
        public string DepartmentName { get; set; } = string.Empty;

        /// <summary>Best available department label for list tiles.</summary>
        [JsonIgnore]
        public string DepartmentDisplay =>
            !string.IsNullOrWhiteSpace(Dept) ? Dept.Trim()
            : !string.IsNullOrWhiteSpace(DepartmentName) ? DepartmentName.Trim()
            : string.Empty;

        [JsonProperty("isActive")]
        public string IsActive { get; set; } = "0";

        [JsonProperty("isConfirmed")]
        public string IsConfirmed { get; set; } = "0";

        [JsonProperty("usertype")]
        public string UserType { get; set; } = "EMPLOYEE";

        public string DisplayLabel =>
            $"{UserTitle} ({EmployeeCode}) — {Username}";
    }

    public class GetUserRequest
    {
        [JsonProperty("adminuser")]
        public string AdminUser { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;

        [JsonProperty("usertype")]
        public string UserType { get; set; } = "EMPLOYEE";

        [JsonProperty("actionof")]
        public string ActionOf { get; set; } = string.Empty;
    }

    public class UserDetailItem
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("usertitle")]
        public string UserTitle { get; set; } = string.Empty;

        [JsonProperty("dept")]
        public string Dept { get; set; } = string.Empty;

        [JsonProperty("desg")]
        public string Desg { get; set; } = string.Empty;

        [JsonProperty("isActive")]
        public string IsActive { get; set; } = "0";

        [JsonProperty("isConfirmed")]
        public string IsConfirmed { get; set; } = "0";

        [JsonProperty("usertype")]
        public string UserType { get; set; } = "EMPLOYEE";
    }

    public class AdminUserManagementRequest
    {
        [JsonProperty("adminuser")]
        public string AdminUser { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;

        [JsonProperty("usertype")]
        public string UserType { get; set; } = "EMPLOYEE";

        [JsonProperty("actionof")]
        public string ActionOf { get; set; } = string.Empty;
    }

    /// <summary>
    /// Item from <c>GetAppTypes</c> (type=APP or type=APP_MOD).
    /// Display text comes from API field <c>apptypedesc</c>; id from <c>apptypeid</c>.
    /// </summary>
    public class AppTypeItem
    {
        /// <summary>API <c>apptypeid</c> — used as parentAppId when loading modules.</summary>
        public string AppTypeId { get; set; } = string.Empty;

        /// <summary>API <c>apptypedesc</c> — shown on the app/module button.</summary>
        public string AppTypeDesc { get; set; } = string.Empty;

        /// <summary>Alias of <see cref="AppTypeDesc"/> for older view bindings.</summary>
        public string Name
        {
            get => AppTypeDesc;
            set => AppTypeDesc = value;
        }

        public string? ParentAppId { get; set; }

        public string? Type { get; set; }

        public string? Icon { get; set; }
    }

    public class MenuItemDto
    {
        [JsonProperty("menuid")]
        public string MenuId { get; set; } = string.Empty;

        [JsonProperty("menudesc")]
        public string MenuDesc { get; set; } = string.Empty;

        [JsonProperty("menuicon")]
        public string? MenuIcon { get; set; }

        [JsonProperty("isEnable")]
        public string IsEnable { get; set; } = "0";

        [JsonProperty("isVisible")]
        public string IsVisible { get; set; } = "0";

        [JsonIgnore]
        public bool Enabled
        {
            get => IsEnable == "1";
            set => IsEnable = value ? "1" : "0";
        }
    }

    public class PinEmailRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("usertype")]
        public string UserType { get; set; } = "DEALER";

        [JsonProperty("pincode")]
        public string PinCode { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;

        [JsonProperty("usertype")]
        public string UserType { get; set; } = "EMPLOYEE";

        [JsonProperty("pincode")]
        public string PinCode { get; set; } = string.Empty;
    }

    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? RawMessage { get; set; }
        public T? Data { get; set; }
    }
}
