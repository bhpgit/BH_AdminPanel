using BH_Admin.Filters;
using BH_Admin.Models;
using BH_Admin.Models.Api;
using BH_Admin.Models.ViewModels;
using BH_Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BH_Admin.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly IBhpApiService _api;

        public AdminController(IBhpApiService api)
        {
            _api = api;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? code, CancellationToken ct)
        {
            var admin = HttpContext.Session.GetUser()!;
            var usersResult = await _api.GetRegisteredUsersAsync(admin, ct: ct);

            var vm = new AdminHomeViewModel
            {
                Admin = admin,
                Users = usersResult.Data?
                    .OrderBy(u => u.UserTitle)
                    .ThenBy(u => u.EmployeeCode)
                    .ToList() ?? new(),
                SelectedEmployeeCode = code
            };

            if (!usersResult.Success)
            {
                vm.IsError = true;
                vm.Message = usersResult.RawMessage ?? "Unable to load users.";
            }

            if (!string.IsNullOrWhiteSpace(code))
            {
                var detail = await _api.GetUserAsync(admin, code, ct: ct);
                if (detail.Success)
                    vm.SelectedUser = detail.Data;
                else
                {
                    vm.IsError = true;
                    vm.Message = detail.RawMessage ?? "Unable to load selected user.";
                }
            }

            if (TempData["Message"] != null)
                vm.Message = TempData["Message"]?.ToString();
            if (TempData["IsError"] != null)
                vm.IsError = string.Equals(TempData["IsError"]?.ToString(), "true", StringComparison.OrdinalIgnoreCase);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SelectUser(string employeeCode)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                TempData["Message"] = "Please select a user.";
                TempData["IsError"] = "true";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index), new { code = employeeCode });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunAction(AdminActionRequest request, CancellationToken ct)
        {
            var admin = HttpContext.Session.GetUser()!;
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CA", "AA", "DA", "RP", "RU" };
            if (!allowed.Contains(request.ActionOf))
            {
                TempData["Message"] = "Unknown action.";
                TempData["IsError"] = "true";
                return RedirectToAction(nameof(Index), new { code = request.Code });
            }

            if (request.ActionOf.Equals("RU", StringComparison.OrdinalIgnoreCase) && !admin.IsSuperAdmin)
            {
                TempData["Message"] = "Remove Account is available for Super Admin only.";
                TempData["IsError"] = "true";
                return RedirectToAction(nameof(Index), new { code = request.Code });
            }

            var result = await _api.AdminUserManagementAsync(
                admin,
                request.Username,
                request.Code,
                string.IsNullOrWhiteSpace(request.UserType) ? "EMPLOYEE" : request.UserType,
                request.ActionOf,
                ct);

            TempData["Message"] = result.RawMessage ?? (result.Success ? "Done." : "Action failed.");
            TempData["IsError"] = result.Success ? "false" : "true";
            return RedirectToAction(nameof(Index), new { code = request.Code });
        }

        /// <summary>
        /// Legacy full-page route. Menu Access now lives as a slide-over on User Management.
        /// </summary>
        [HttpGet]
        public IActionResult Menus(string employeeId, string username, string? code, string? title)
        {
            if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(employeeId))
            {
                TempData["Message"] = "Select a user before managing menus.";
                TempData["IsError"] = "true";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index), new { code, menus = 1 });
        }

        /// <summary>
        /// Step 1 — apps grid (<c>GetAppTypes?type=APP</c>).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> MenusPanel(string employeeId, string username, string? code, string? title, CancellationToken ct)
        {
            var admin = HttpContext.Session.GetUser()!;
            var vm = CreateMenuAccessVm(admin, employeeId, username, code, title, step: "apps");

            if (string.IsNullOrWhiteSpace(employeeId) || string.IsNullOrWhiteSpace(username))
            {
                vm.IsError = true;
                vm.Message = "Select a user before managing menus.";
                return PartialView("_MenuAccessShell", vm);
            }

            var apps = await _api.GetAppTypesAsync(admin, "APP", parentAppId: null, ct);
            vm.Apps = apps.Data ?? new();
            if (!apps.Success)
            {
                vm.IsError = true;
                vm.Message = apps.RawMessage ?? "Unable to load apps.";
            }

            return PartialView("_MenuAccessShell", vm);
        }

        /// <summary>
        /// Step 2 — modules for a selected app (<c>GetAppTypes?type=APP_MOD&amp;parentAppId=…</c>).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> MenuModulesPanel(
            string employeeId,
            string username,
            string appId,
            string? appName,
            string? code,
            string? title,
            CancellationToken ct)
        {
            var admin = HttpContext.Session.GetUser()!;
            var vm = CreateMenuAccessVm(admin, employeeId, username, code, title, step: "modules");
            vm.SelectedAppId = appId ?? string.Empty;
            vm.SelectedAppName = appName ?? string.Empty;

            if (string.IsNullOrWhiteSpace(appId))
            {
                vm.IsError = true;
                vm.Message = "Select an app first.";
                return PartialView("_MenuAccessShell", vm);
            }

            var modules = await _api.GetAppTypesAsync(admin, "APP_MOD", appId, ct);
            vm.Modules = modules.Data ?? new();
            if (!modules.Success)
            {
                vm.IsError = true;
                vm.Message = modules.RawMessage ?? "Unable to load modules.";
            }

            return PartialView("_MenuAccessShell", vm);
        }

        /// <summary>
        /// Step 3 — menus for the selected module (<c>GetModuleMenuList?appTypeId=</c>).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> MenuListPanel(
            string employeeId,
            string username,
            string? code,
            string? title,
            string? appId,
            string? appName,
            string? moduleId,
            string? moduleName,
            CancellationToken ct)
        {
            var admin = HttpContext.Session.GetUser()!;
            var vm = CreateMenuAccessVm(admin, employeeId, username, code, title, step: "menus");
            vm.SelectedAppId = appId ?? string.Empty;
            vm.SelectedAppName = appName ?? string.Empty;
            vm.SelectedModuleId = moduleId ?? string.Empty;
            vm.SelectedModuleName = moduleName ?? string.Empty;

            if (string.IsNullOrWhiteSpace(employeeId) || string.IsNullOrWhiteSpace(username))
            {
                vm.IsError = true;
                vm.Message = "Select a user before managing menus.";
                return PartialView("_MenuAccessShell", vm);
            }

            if (string.IsNullOrWhiteSpace(moduleId))
            {
                vm.IsError = true;
                vm.Message = "Select a module first.";
                return PartialView("_MenuAccessShell", vm);
            }

            // var menus = await _api.GetMenuListAsync(admin, employeeId, username, appId, moduleId, ct);
            var menus = await _api.GetModuleMenuListAsync(admin, moduleId, employeeId, username, ct);
            vm.Menus = menus.Data ?? new();
            if (!menus.Success)
            {
                vm.IsError = true;
                vm.Message = menus.RawMessage ?? "Unable to load menus.";
            }

            return PartialView("_MenuAccessShell", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveMenus(MenuAccessViewModel model, CancellationToken ct)
        {
            var admin = HttpContext.Session.GetUser()!;
            var wantsJson = WantsJsonResponse();

            // Save merges into the FULL user menu list (GetMenuList), then SetAccessMenutoUser.
            var current = await _api.GetMenuListAsync(
                admin,
                model.TargetEmployeeId,
                model.TargetUsername,
                model.SelectedAppId,
                model.SelectedModuleId,
                ct);

            if (!current.Success || current.Data == null)
                return SaveMenusResponse(
                    wantsJson,
                    success: false,
                    message: current.RawMessage ?? "Unable to reload menus before save.",
                    model);

            var postedById = (model.Menus ?? new List<MenuItemDto>())
                .Where(m => !string.IsNullOrWhiteSpace(m.MenuId))
                .GroupBy(m => m.MenuId.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Last(), StringComparer.OrdinalIgnoreCase);

            var matched = 0;
            foreach (var menu in current.Data)
            {
                if (postedById.TryGetValue(menu.MenuId?.Trim() ?? string.Empty, out var posted))
                {
                    var enable = (posted.IsEnable ?? string.Empty).Trim() == "1" ? "1" : "0";
                    menu.IsEnable = enable;
                    menu.IsVisible = enable;
                    matched++;
                }
            }

            foreach (var posted in postedById.Values)
            {
                var id = posted.MenuId.Trim();
                if (current.Data.Any(m => string.Equals(m.MenuId?.Trim(), id, StringComparison.OrdinalIgnoreCase)))
                    continue;

                var enable = (posted.IsEnable ?? string.Empty).Trim() == "1" ? "1" : "0";
                current.Data.Add(new MenuItemDto
                {
                    MenuId = id,
                    MenuDesc = posted.MenuDesc ?? string.Empty,
                    MenuIcon = posted.MenuIcon,
                    IsEnable = enable,
                    IsVisible = enable
                });
                matched++;
            }

            if (postedById.Count > 0 && matched == 0)
                return SaveMenusResponse(
                    wantsJson,
                    success: false,
                    message: "Menu IDs from this module did not match GetMenuList — nothing was saved.",
                    model);

            var result = await _api.SetAccessMenuToUserAsync(admin, model.TargetEmployeeId, current.Data, ct);
            var message = result.RawMessage ?? (result.Success ? "Menu access updated." : "Menu save failed.");
            return SaveMenusResponse(wantsJson, result.Success, message, model);
        }

        private bool WantsJsonResponse()
        {
            if (string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
                return true;

            var accept = Request.Headers.Accept.ToString();
            return accept.Contains("application/json", StringComparison.OrdinalIgnoreCase);
        }

        private IActionResult SaveMenusResponse(bool wantsJson, bool success, string message, MenuAccessViewModel model)
        {
            if (wantsJson)
            {
                return Json(new
                {
                    success,
                    message
                });
            }

            TempData["Message"] = message;
            TempData["IsError"] = success ? "false" : "true";
            return RedirectToAction(nameof(Index), new
            {
                code = model.TargetEmployeeCode,
                menus = 1,
                appId = model.SelectedAppId,
                appName = model.SelectedAppName,
                moduleId = model.SelectedModuleId,
                moduleName = model.SelectedModuleName
            });
        }

        private static MenuAccessViewModel CreateMenuAccessVm(
            SessionUser admin,
            string? employeeId,
            string? username,
            string? code,
            string? title,
            string step) => new()
        {
            Admin = admin,
            TargetEmployeeId = employeeId ?? string.Empty,
            TargetEmployeeCode = code ?? string.Empty,
            TargetUsername = username ?? string.Empty,
            TargetTitle = title ?? username ?? string.Empty,
            Step = step
        };
    }
}
