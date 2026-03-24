using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using RetailOrdering.MVC.Helpers;
using System.Net.NetworkInformation;

namespace RetailOrdering.MVC.Helpers
{
    public static class SessionHelper
    {
        public static void SetToken(HttpContext context, string token)
        {
            context.Session.SetString("Token", token);
        }

        public static string GetToken(HttpContext context)
        {
            return context.Session.GetString("Token");
        }

        public static void SetRole(HttpContext context, string role)
        {
            context.Session.SetString("Role", role);
        }

        public static string GetRole(HttpContext context)
        {
            return context.Session.GetString("Role");
        }

        public static void Clear(HttpContext context)
        {
            context.Session.Clear();
        }
    }
}