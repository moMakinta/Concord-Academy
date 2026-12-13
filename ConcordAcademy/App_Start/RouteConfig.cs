using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ConcordAcademy
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Public marketing pages - these paths match the live concordacademy.co.za site exactly,
            // so links from the real site (or old bookmarks) keep working if this app replaces it.
            routes.MapRoute("WhyUs", "why-choose-us", new { controller = "Site", action = "WhyUs" });
            routes.MapRoute("ApplyForm", "applications/apply", new { controller = "Applications", action = "Apply" });

            // Staff review screens live under "applications/manage" - the bare "applications"
            // path below is the public marketing page and would otherwise swallow a bare
            // "/Applications" request before it could ever reach ApplicationsController.Index.
            routes.MapRoute("ApplicationsManage", "applications/manage", new { controller = "Applications", action = "Index" });
            routes.MapRoute("ApplicationsReview", "applications/manage/{id}", new { controller = "Applications", action = "Review" });

            routes.MapRoute("Admissions", "applications", new { controller = "Site", action = "Admissions" });
            routes.MapRoute("StudentAffairsPublic", "student-affairs", new { controller = "Site", action = "StudentAffairsPublic" });
            routes.MapRoute("Leadership", "executive-management", new { controller = "Site", action = "Leadership" });
            routes.MapRoute("Donations", "donations", new { controller = "Site", action = "Donations" });
            routes.MapRoute("Contact", "contact", new { controller = "Site", action = "Contact" });

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
