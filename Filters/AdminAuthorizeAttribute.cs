using BH_Admin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace BH_Admin.Filters
{
    public static class SessionKeys
    {
        public const string User = "BhpAdminUser";
    }

    public static class SessionExtensions
    {
        public static void SetUser(this ISession session, SessionUser user)
        {
            session.SetString(SessionKeys.User, JsonConvert.SerializeObject(user));
        }

        public static SessionUser? GetUser(this ISession session)
        {
            var json = session.GetString(SessionKeys.User);
            return string.IsNullOrWhiteSpace(json)
                ? null
                : JsonConvert.DeserializeObject<SessionUser>(json);
        }

        public static void ClearUser(this ISession session) => session.Remove(SessionKeys.User);
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public bool RequireDisclaimer { get; set; } = true;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.Session.GetUser();
            if (user == null || string.IsNullOrWhiteSpace(user.JwtToken))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (RequireDisclaimer && !user.DisclaimerAccepted)
            {
                context.Result = new RedirectToActionResult("Disclaimer", "Account", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
