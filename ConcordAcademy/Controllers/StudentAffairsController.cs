using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using ConcordAcademy.Models;
using ConcordAcademy.Services;

namespace ConcordAcademy.Controllers
{
    [Authorize(Roles = Roles.StudentAffairs)]
    public class StudentAffairsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        private ApplicationUserManager UserManager => HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();

        public ActionResult Index(string search)
        {
            var studentRoleId = db.Roles.Single(r => r.Name == Roles.Student).Id;

            var students = db.Users
                .Where(u => u.Roles.Any(r => r.RoleId == studentRoleId))
                .ToList()
                .Where(u => string.IsNullOrEmpty(search)
                    || (u.FullName != null && u.FullName.ToLower().Contains(search.ToLower()))
                    || (u.StudentNumber != null && u.StudentNumber.ToLower().Contains(search.ToLower())))
                .OrderBy(u => u.FullName)
                .ToList();

            ViewBag.Search = search;
            return View(students);
        }

        public ActionResult StudentDetail(string id)
        {
            var student = db.Users.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }

            var enrollments = db.Enrollments.Where(e => e.StudentId == id).ToList();
            var portfolio = db.PortfolioItems.Where(p => p.StudentId == id).OrderByDescending(p => p.DateAchieved).ToList();
            var placements = db.PlacementRecords.Where(p => p.StudentId == id).OrderByDescending(p => p.StartDate).ToList();
            var qualifications = db.Qualifications.Where(q => q.IsPublished).OrderBy(q => q.Title).ToList();

            ViewBag.Enrollments = enrollments;
            ViewBag.Portfolio = portfolio;
            ViewBag.Placements = placements;
            ViewBag.Qualifications = qualifications;
            return View(student);
        }

        public ActionResult CreateStudent()
        {
            return View(new CreateStudentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateStudent(CreateStudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                FullName = model.FullName,
                StudentNumber = model.StudentNumber,
                Cohort = model.Cohort,
                IsActive = true
            };

            var result = UserManager.Create(user, model.TemporaryPassword);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                {
                    ModelState.AddModelError("", e);
                }
                return View(model);
            }

            UserManager.AddToRole(user.Id, Roles.Student);

            GoogleSheetsSyncService.SyncStudent(Server, user);

            TempData["Message"] = $"{model.FullName} has been added. Share the temporary password with them directly - it is not emailed automatically.";
            return RedirectToAction("StudentDetail", new { id = user.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enroll(EnrollStudentViewModel model)
        {
            var exists = db.Enrollments.Any(e => e.StudentId == model.StudentId && e.QualificationId == model.QualificationId);
            if (!exists)
            {
                db.Enrollments.Add(new Enrollment
                {
                    StudentId = model.StudentId,
                    QualificationId = model.QualificationId,
                    ExpectedCompletion = model.ExpectedCompletion
                });
                db.SaveChanges();
                TempData["Message"] = "Enrolment added.";
            }

            return RedirectToAction("StudentDetail", new { id = model.StudentId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RecordPlacement(RecordPlacementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Could not save the placement - check the required fields.";
                return RedirectToAction("StudentDetail", new { id = model.StudentId });
            }

            db.PlacementRecords.Add(new PlacementRecord
            {
                StudentId = model.StudentId,
                EmployerName = model.EmployerName,
                Location = model.Location,
                RoleTitle = model.RoleTitle,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Status = model.Status,
                Supervisor = model.Supervisor,
                Notes = model.Notes,
                RecordedByUserId = User.Identity.GetUserId()
            });
            db.SaveChanges();

            TempData["Message"] = "Placement recorded.";
            return RedirectToAction("StudentDetail", new { id = model.StudentId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IssueCertificate(IssueCertificateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Could not issue the certificate - check the required fields.";
                return RedirectToAction("StudentDetail", new { id = model.StudentId });
            }

            db.PortfolioItems.Add(new PortfolioItem
            {
                StudentId = model.StudentId,
                Category = PortfolioCategory.Certification,
                Title = model.Title,
                IssuingOrganisation = model.IssuingOrganisation,
                DateAchieved = model.DateAchieved,
                Description = model.Description,
                IsPublic = true,
                AddedByStaff = true
            });
            db.SaveChanges();

            TempData["Message"] = "Certificate added to the student's portfolio.";
            return RedirectToAction("StudentDetail", new { id = model.StudentId });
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
