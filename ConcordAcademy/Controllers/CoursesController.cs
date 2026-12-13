using System.Linq;
using System.Web.Mvc;
using ConcordAcademy.Models;

namespace ConcordAcademy.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            var qualifications = db.Qualifications
                .Where(q => q.IsPublished)
                .OrderBy(q => q.AwardingBody)
                .ThenBy(q => q.Title)
                .ToList();
            return View(qualifications);
        }

        public ActionResult Details(string slug)
        {
            var qualification = db.Qualifications
                .Where(q => q.Slug == slug && q.IsPublished)
                .SingleOrDefault();

            if (qualification == null)
            {
                return HttpNotFound();
            }

            qualification.Modules.ToList();
            foreach (var module in qualification.Modules)
            {
                module.Lessons.ToList();
            }

            return View(qualification);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
