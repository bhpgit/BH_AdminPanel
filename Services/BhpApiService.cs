using BH_Admin.Models;
using BH_Admin.Models.Api;
using BH_Admin.Options;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace BH_Admin.Services
{
    public interface IBhpApiService
    {
        Task<ApiResult<LoginResponseItem>> LoginAsync(string email, string password, CancellationToken ct = default);
        Task<ApiResult<string>> GetDisclaimerAsync(string dnFor = "SIGN-IN", CancellationToken ct = default);
        Task<ApiResult<List<RegisteredUserItem>>> GetRegisteredUsersAsync(SessionUser admin, string? filter = null, CancellationToken ct = default);
        Task<ApiResult<UserDetailItem>> GetUserAsync(SessionUser admin, string employeeCode, string userType = "EMPLOYEE", CancellationToken ct = default);
        Task<ApiResult<string>> AdminUserManagementAsync(SessionUser admin, string username, string code, string userType, string actionOf, CancellationToken ct = default);
        Task<ApiResult<List<AppTypeItem>>> GetAppTypesAsync(SessionUser admin, string type, string? parentAppId = null, CancellationToken ct = default);
        /// <summary>Full user menu list — used when saving access (SetAccessMenutoUser needs complete set).</summary>
        Task<ApiResult<List<MenuItemDto>>> GetMenuListAsync(SessionUser admin, string employeeId, string username, string? appId = null, string? moduleId = null, CancellationToken ct = default);
        /// <summary>Module-scoped menus + user flags (<c>GetModuleMenuList?appTypeId=&amp;Employeeid=&amp;Username=</c>).</summary>
        Task<ApiResult<List<MenuItemDto>>> GetModuleMenuListAsync(SessionUser admin, string appTypeId, string employeeId, string username, CancellationToken ct = default);
        Task<ApiResult<string>> SetAccessMenuToUserAsync(SessionUser admin, string employeeId, IEnumerable<MenuItemDto> menus, CancellationToken ct = default);
        Task<ApiResult<string>> SendResetPinEmailAsync(string username, string pinCode, CancellationToken ct = default);
        Task<ApiResult<string>> ResetPasswordAsync(string username, string newPassword, string pinCode, CancellationToken ct = default);
    }

    public class BhpApiService : IBhpApiService
    {
        private readonly HttpClient _http;
        private readonly BhpApiOptions _options;
        private readonly ILogger<BhpApiService> _logger;

        public BhpApiService(HttpClient http, IOptions<BhpApiOptions> options, ILogger<BhpApiService> logger)
        {
            _http = http;
            _options = options.Value;
            _logger = logger;
            if (_http.BaseAddress == null)
                _http.BaseAddress = new Uri(_options.BaseUrl.TrimEnd('/') + "/");
        }

        public async Task<ApiResult<LoginResponseItem>> LoginAsync(string email, string password, CancellationToken ct = default)
        {
            var body = new LoginRequest
            {
                EmailId = email,
                Password = password,
                Platform = _options.LoginPlatform,
                FcmToken = _options.DefaultFcmToken,
                AppVersion = _options.AppVersion
            };

            var url = $"api/Bhp/CustomLogin?usertype={Uri.EscapeDataString(_options.UserType)}&userrole={Uri.EscapeDataString(_options.UserRole)}";
            var result = await SendAsync(HttpMethod.Post, url, body, bearerToken: null, ct);
            if (!result.Success)
                return Fail<LoginResponseItem>(result);

            try
            {
                var list = JsonConvert.DeserializeObject<List<LoginResponseItem>>(result.RawMessage ?? "[]");
                var first = list?.FirstOrDefault();
                if (first == null || string.IsNullOrWhiteSpace(first.JwtToken))
                    return new ApiResult<LoginResponseItem> { Success = false, StatusCode = result.StatusCode, RawMessage = "Login succeeded but no user token returned." };

                return new ApiResult<LoginResponseItem> { Success = true, StatusCode = result.StatusCode, Data = first, RawMessage = result.RawMessage };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse login response");
                return new ApiResult<LoginResponseItem> { Success = false, StatusCode = result.StatusCode, RawMessage = result.RawMessage };
            }
        }

        public async Task<ApiResult<string>> GetDisclaimerAsync(string dnFor = "SIGN-IN", CancellationToken ct = default)
        {
            var result = await SendAsync(HttpMethod.Post, $"api/LM/GetDisclaimerNotice?dnFor={Uri.EscapeDataString(dnFor)}", new { }, bearerToken: null, ct);
            if (!result.Success)
                return Fail<string>(result);

            var text = UnwrapJsonString(result.RawMessage);
            return new ApiResult<string> { Success = true, StatusCode = result.StatusCode, Data = text, RawMessage = text };
        }

        public async Task<ApiResult<List<RegisteredUserItem>>> GetRegisteredUsersAsync(SessionUser admin, string? filter = null, CancellationToken ct = default)
        {
            var url = $"api/Bhp/GetRegisteredUsersList?employeeid={admin.EmployeeId}&username=-";
            var body = new { filter = filter ?? string.Empty };
            var result = await SendAsync(HttpMethod.Post, url, body, admin.JwtToken, ct);
            if (!result.Success)
                return Fail<List<RegisteredUserItem>>(result);

            var list = JsonConvert.DeserializeObject<List<RegisteredUserItem>>(result.RawMessage ?? "[]") ?? new();
            return new ApiResult<List<RegisteredUserItem>> { Success = true, StatusCode = result.StatusCode, Data = list, RawMessage = result.RawMessage };
        }

        public async Task<ApiResult<UserDetailItem>> GetUserAsync(SessionUser admin, string employeeCode, string userType = "EMPLOYEE", CancellationToken ct = default)
        {
            var body = new GetUserRequest
            {
                AdminUser = admin.Username,
                Username = string.Empty,
                Code = employeeCode,
                UserType = userType,
                ActionOf = string.Empty
            };
            var result = await SendAsync(HttpMethod.Post, "api/Bhp/GetUser", body, admin.JwtToken, ct);
            if (!result.Success)
                return Fail<UserDetailItem>(result);

            var list = JsonConvert.DeserializeObject<List<UserDetailItem>>(result.RawMessage ?? "[]");
            var first = list?.FirstOrDefault();
            if (first == null)
                return new ApiResult<UserDetailItem> { Success = false, StatusCode = result.StatusCode, RawMessage = "User not found." };

            return new ApiResult<UserDetailItem> { Success = true, StatusCode = result.StatusCode, Data = first, RawMessage = result.RawMessage };
        }

        public async Task<ApiResult<string>> AdminUserManagementAsync(SessionUser admin, string username, string code, string userType, string actionOf, CancellationToken ct = default)
        {
            var body = new AdminUserManagementRequest
            {
                AdminUser = admin.Username,
                Username = username,
                Code = code,
                UserType = userType,
                ActionOf = actionOf
            };
            var result = await SendAsync(HttpMethod.Post, "api/Bhp/AdminUserManagement", body, admin.JwtToken, ct);
            var message = UnwrapJsonString(result.RawMessage);
            return new ApiResult<string>
            {
                Success = result.Success,
                StatusCode = result.StatusCode,
                Data = message,
                RawMessage = message
            };
        }

        public async Task<ApiResult<List<AppTypeItem>>> GetAppTypesAsync(SessionUser admin, string type, string? parentAppId = null, CancellationToken ct = default)
        {
            var url = $"api/Bhp/GetAppTypes?type={Uri.EscapeDataString(type ?? string.Empty)}";
            if (!string.IsNullOrWhiteSpace(parentAppId))
                url += $"&parentAppId={Uri.EscapeDataString(parentAppId)}";

            // Prefer GET (query-style endpoint); fall back to POST if the host rejects GET.
            var result = await SendAsync(HttpMethod.Get, url, body: null, admin.JwtToken, ct);
            if (!result.Success && (result.StatusCode == 405 || result.StatusCode == 404 || result.StatusCode == 400))
                result = await SendAsync(HttpMethod.Post, url, new { }, admin.JwtToken, ct);

            if (!result.Success)
                return Fail<List<AppTypeItem>>(result);

            var list = DeserializeAppTypes(result.RawMessage);
            _logger.LogInformation("GetAppTypes type={Type} parent={Parent} count={Count}", type, parentAppId, list.Count);
            return new ApiResult<List<AppTypeItem>> { Success = true, StatusCode = result.StatusCode, Data = list, RawMessage = result.RawMessage };
        }

        /// <summary>Full user menus — used on toggle save before SetAccessMenutoUser.</summary>
        public async Task<ApiResult<List<MenuItemDto>>> GetMenuListAsync(
            SessionUser admin,
            string employeeId,
            string username,
            string? appId = null,
            string? moduleId = null,
            CancellationToken ct = default)
        {
            var url = $"api/BHP/GetMenuList?Employeeid={Uri.EscapeDataString(employeeId)}&Username={Uri.EscapeDataString(username)}";
            if (!string.IsNullOrWhiteSpace(appId))
                url += $"&appId={Uri.EscapeDataString(appId)}";
            if (!string.IsNullOrWhiteSpace(moduleId))
                url += $"&moduleId={Uri.EscapeDataString(moduleId)}&parentAppId={Uri.EscapeDataString(moduleId)}";

            var result = await SendAsync(HttpMethod.Post, url, new { }, admin.JwtToken, ct);
            if (!result.Success)
                return Fail<List<MenuItemDto>>(result);

            var list = DeserializeMenus(result.RawMessage);
            return new ApiResult<List<MenuItemDto>> { Success = true, StatusCode = result.StatusCode, Data = list, RawMessage = result.RawMessage };
        }

        /// <summary>
        /// Module menus + user access flags:
        /// <c>api/Bhp/GetModuleMenuList?appTypeId=&amp;Employeeid=&amp;Username=</c>.
        /// </summary>
        public async Task<ApiResult<List<MenuItemDto>>> GetModuleMenuListAsync(
            SessionUser admin,
            string appTypeId,
            string employeeId,
            string username,
            CancellationToken ct = default)
        {
            var url =
                $"api/Bhp/GetModuleMenuList" +
                $"?appTypeId={Uri.EscapeDataString(appTypeId ?? string.Empty)}" +
                $"&Employeeid={Uri.EscapeDataString(employeeId ?? string.Empty)}" +
                $"&Username={Uri.EscapeDataString(username ?? string.Empty)}";

            var result = await SendAsync(HttpMethod.Get, url, body: null, admin.JwtToken, ct);
            if (!result.Success && (result.StatusCode == 405 || result.StatusCode == 404 || result.StatusCode == 400))
                result = await SendAsync(HttpMethod.Post, url, new { }, admin.JwtToken, ct);
            if (!result.Success)
                return Fail<List<MenuItemDto>>(result);

            var list = DeserializeMenus(result.RawMessage);
            _logger.LogInformation(
                "GetModuleMenuList appTypeId={AppTypeId} employee={EmployeeId} count={Count}",
                appTypeId, employeeId, list.Count);
            return new ApiResult<List<MenuItemDto>> { Success = true, StatusCode = result.StatusCode, Data = list, RawMessage = result.RawMessage };
        }

        private static List<AppTypeItem> DeserializeAppTypes(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return new List<AppTypeItem>();

            try
            {
                var token = JsonConvert.DeserializeObject<Newtonsoft.Json.Linq.JToken>(raw);
                var array = token as Newtonsoft.Json.Linq.JArray
                    ?? (token as Newtonsoft.Json.Linq.JObject)?["data"] as Newtonsoft.Json.Linq.JArray
                    ?? (token as Newtonsoft.Json.Linq.JObject)?["Data"] as Newtonsoft.Json.Linq.JArray
                    ?? new Newtonsoft.Json.Linq.JArray();

                var list = new List<AppTypeItem>();
                foreach (var item in array)
                {
                    string Read(params string[] names)
                    {
                        foreach (var name in names)
                        {
                            var v = item[name]?.ToString();
                            if (!string.IsNullOrWhiteSpace(v))
                                return v.Trim();
                        }

                        if (item is Newtonsoft.Json.Linq.JObject obj)
                        {
                            foreach (var name in names)
                            {
                                var prop = obj.Properties()
                                    .FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
                                if (prop != null && !string.IsNullOrWhiteSpace(prop.Value?.ToString()))
                                    return prop.Value!.ToString()!.Trim();
                            }
                        }

                        return string.Empty;
                    }

                    // Primary API fields: apptypeid + apptypedesc
                    var id = Read(
                        "apptypeid", "AppTypeId", "AppTypeID", "appTypeId",
                        "id", "Id", "ID");
                    var desc = Read(
                        "apptypedesc", "AppTypeDesc", "appTypeDesc", "APPTYPEDESC",
                        "name", "Name",
                        "description", "Description", "desc", "Desc");
                    if (string.IsNullOrWhiteSpace(id) && string.IsNullOrWhiteSpace(desc))
                        continue;

                    list.Add(new AppTypeItem
                    {
                        AppTypeId = id,
                        AppTypeDesc = string.IsNullOrWhiteSpace(desc) ? id : desc,
                        ParentAppId = NullIfEmpty(Read("parentappid", "parentAppId", "ParentAppId")),
                        Type = NullIfEmpty(Read("type", "Type", "apptype", "AppType")),
                        Icon = NullIfEmpty(Read("icon", "Icon", "appicon", "AppIcon"))
                    });
                }

                return list;
            }
            catch
            {
                return JsonConvert.DeserializeObject<List<AppTypeItem>>(raw) ?? new List<AppTypeItem>();
            }
        }

        private static string? NullIfEmpty(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value;

        private static List<MenuItemDto> DeserializeMenus(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return new List<MenuItemDto>();

            try
            {
                var token = JsonConvert.DeserializeObject<Newtonsoft.Json.Linq.JToken>(raw);
                var array = token as Newtonsoft.Json.Linq.JArray
                    ?? (token as Newtonsoft.Json.Linq.JObject)?["data"] as Newtonsoft.Json.Linq.JArray
                    ?? new Newtonsoft.Json.Linq.JArray();

                var list = new List<MenuItemDto>();
                foreach (var item in array)
                {
                    string Read(params string[] names)
                    {
                        foreach (var name in names)
                        {
                            var v = item[name]?.ToString();
                            if (!string.IsNullOrWhiteSpace(v))
                                return v.Trim();
                        }
                        // case-insensitive fallback
                        if (item is Newtonsoft.Json.Linq.JObject obj)
                        {
                            foreach (var name in names)
                            {
                                var prop = obj.Properties()
                                    .FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
                                if (prop != null && !string.IsNullOrWhiteSpace(prop.Value?.ToString()))
                                    return prop.Value!.ToString()!.Trim();
                            }
                        }
                        return string.Empty;
                    }

                    var enable = Read("isenable", "isEnable", "IsEnable");
                    var visible = Read("isvisible", "isVisible", "IsVisible");

                    list.Add(new MenuItemDto
                    {
                        MenuId = Read("menuid", "menuId", "MenuId", "id", "Id", "ID"),
                        MenuDesc = Read("menudesc", "menuDesc", "MenuDesc", "name", "Name", "desc", "Desc"),
                        MenuIcon = Read("menuicon", "menuIcon", "MenuIcon", "icon", "Icon"),
                        IsEnable = enable == "1" ? "1" : "0",
                        IsVisible = visible == "1" ? "1" : "0"
                    });
                }

                return list;
            }
            catch
            {
                return JsonConvert.DeserializeObject<List<MenuItemDto>>(raw) ?? new List<MenuItemDto>();
            }
        }

        public async Task<ApiResult<string>> SetAccessMenuToUserAsync(SessionUser admin, string employeeId, IEnumerable<MenuItemDto> menus, CancellationToken ct = default)
        {
            // API expects exactly: menuid, menudesc, isvisible, isenable (lowercase).
            var payload = menus.Select(m => new Dictionary<string, string>
            {
                ["menuid"] = m.MenuId ?? string.Empty,
                ["menudesc"] = m.MenuDesc ?? string.Empty,
                ["isvisible"] = string.IsNullOrWhiteSpace(m.IsVisible) ? "0" : m.IsVisible,
                ["isenable"] = string.IsNullOrWhiteSpace(m.IsEnable) ? "0" : m.IsEnable
            }).ToList();

            var url = $"api/Bhp/SetAccessMenutoUser?employeeid={Uri.EscapeDataString(employeeId)}";
            var result = await SendAsync(HttpMethod.Post, url, payload, admin.JwtToken, ct);
            var message = UnwrapJsonString(result.RawMessage);
                return new ApiResult<string>
            {
                Success = result.Success,
                StatusCode = result.StatusCode,
                Data = message,
                RawMessage = message
            };
        }

        public async Task<ApiResult<string>> SendResetPinEmailAsync(string username, string pinCode, CancellationToken ct = default)
        {
            var body = new PinEmailRequest { Username = username, UserType = "DEALER", PinCode = pinCode };
            var result = await SendAsync(HttpMethod.Post, "api/Bhp/CustomPinEmail?UseOf=Reset%20Password", body, bearerToken: null, ct);
            var message = UnwrapJsonString(result.RawMessage);
            return new ApiResult<string> { Success = result.Success, StatusCode = result.StatusCode, Data = message, RawMessage = message };
        }

        public async Task<ApiResult<string>> ResetPasswordAsync(string username, string newPassword, string pinCode, CancellationToken ct = default)
        {
            var body = new ResetPasswordRequest
            {
                Username = username,
                Password = newPassword,
                UserType = "EMPLOYEE",
                PinCode = pinCode
            };
            var result = await SendAsync(HttpMethod.Post, "api/Bhp/CustomResetPassword?UseOf=Reset%20Password", body, bearerToken: null, ct);
            var message = UnwrapJsonString(result.RawMessage);
            return new ApiResult<string> { Success = result.Success, StatusCode = result.StatusCode, Data = message, RawMessage = message };
        }

        private async Task<ApiResult<string>> SendAsync(HttpMethod method, string relativeUrl, object? body, string? bearerToken, CancellationToken ct)
        {
            using var request = new HttpRequestMessage(method, relativeUrl);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrWhiteSpace(bearerToken))
            {
                var token = bearerToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                    ? bearerToken["Bearer ".Length..]
                    : bearerToken;
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            if (body != null)
            {
                var json = JsonConvert.SerializeObject(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            try
            {
                using var response = await _http.SendAsync(request, ct);
                var text = await response.Content.ReadAsStringAsync(ct);
                return new ApiResult<string>
                {
                    Success = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    RawMessage = text,
                    Data = text
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API call failed: {Url}", relativeUrl);
                return new ApiResult<string> { Success = false, StatusCode = 0, RawMessage = ex.Message };
            }
        }

        private static ApiResult<T> Fail<T>(ApiResult<string> source) => new()
        {
            Success = false,
            StatusCode = source.StatusCode,
            RawMessage = UnwrapJsonString(source.RawMessage)
        };

        private static string UnwrapJsonString(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;
            try
            {
                var s = JsonConvert.DeserializeObject<string>(raw);
                return s ?? raw.Trim('"');
            }
            catch
            {
                return raw.Trim().Trim('"');
            }
        }
    }
}

