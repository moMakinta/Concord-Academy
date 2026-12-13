using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ConcordAcademy.Models;

namespace ConcordAcademy.Controllers
{
    [Authorize(Roles = Roles.StudentAffairs)]
    public class AssessmentsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            var assessments = db.Assessments
                .OrderByDescending(a => a.CreatedOn)
                .ToList();

            var submissionCounts = db.Submissions
                .GroupBy(s => s.AssessmentId)
                .ToDictionary(g => g.Key, g => g.Count());
            var ungradedCounts = db.Submissions
                .Where(s => s.Status == SubmissionStatus.Submitted)
                .GroupBy(s => s.AssessmentId)
                .ToDictionary(g => g.Key, g => g.Count());

            ViewBag.SubmissionCounts = submissionCounts;
            ViewBag.UngradedCounts = ungradedCounts;
            return View(assessments);
        }

        public ActionResult Create()
        {
            // list every module so the dropdown on the Create page can show them all
            ViewBag.Modules = db.CourseModules
                .OrderBy(m => m.Qualification.Title)
                .ThenBy(m => m.Order)
                .ToList();
            return View(new AssessmentCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AssessmentCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // need the module list again so the dropdown still shows on the error page
                ViewBag.Modules = db.CourseModules
                    .OrderBy(m => m.Qualification.Title)
                    .ThenBy(m => m.Order)
                    .ToList();
                return View(model);
            }

            db.Assessments.Add(new Assessment
            {
                CourseModuleId = model.CourseModuleId,
                Title = model.Title,
                Instructions = model.Instructions,
                AssessmentType = model.AssessmentType,
                DueDate = model.DueDate,
                MaxScore = model.MaxScore,
                IsPublished = true
            });
            db.SaveChanges();

            TempData["Message"] = "Assessment published.";
            return RedirectToAction("Index");
        }

        public ActionResult Submissions(int id)
        {
            var assessment = db.Assessments.Find(id);
            if (assessment == null)
            {
                return HttpNotFound();
            }

            var submissions = db.Submissions
                .Where(s => s.AssessmentId == id)
                .OrderByDescending(s => s.SubmittedOn)
                .ToList();

            ViewBag.Assessment = assessment;
            return View(submissions);
        }

        public ActionResult Grade(int id)
        {
            var submission = db.Submissions.Find(id);
            if (submission == null)
            {
                return HttpNotFound();
            }

            ViewBag.Submission = submission;
            return View(new GradeSubmissionViewModel
            {
                SubmissionId = submission.Id,
                Score = submission.Score ?? 0,
                Feedback = submission.Feedback
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Grade(GradeSubmissionViewModel model)
        {
            var submission = db.Submissions.Find(model.SubmissionId);
            if (submission == null)
            {
                return HttpNotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Submission = submission;
                return View(model);
            }

            submission.Score = model.Score;
            submission.Feedback = model.Feedback;
            submission.Status = model.Status;
            submission.GradedOn = DateTime.UtcNow;
            submission.GradedByUserId = User.Identity.GetUserId();
            db.SaveChanges();

            TempData["Message"] = "Grade saved.";
            return RedirectToAction("Submissions", new { id = submission.AssessmentId });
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
