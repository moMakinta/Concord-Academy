using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ConcordAcademy.Models;

namespace ConcordAcademy.Controllers
{
    [Authorize(Roles = Roles.Student)]
    public class LearningController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        private string CurrentUserId => User.Identity.GetUserId();

        public ActionResult Index()
        {
            var enrollments = db.Enrollments
                .Where(e => e.StudentId == CurrentUserId)
                .ToList();

            foreach (var enrollment in enrollments)
            {
                enrollment.Qualification.Modules.ToList();
                enrollment.LessonProgresses.ToList();
            }

            return View(enrollments);
        }

        public ActionResult Module(int id)
        {
            var module = db.CourseModules.Find(id);
            if (module == null)
            {
                return HttpNotFound();
            }

            var enrollment = db.Enrollments
                .SingleOrDefault(e => e.StudentId == CurrentUserId && e.QualificationId == module.QualificationId);

            if (enrollment == null)
            {
                return new HttpStatusCodeResult(403, "You are not enrolled in this qualification.");
            }

            module.Lessons.ToList();
            var completedLessonIds = db.LessonProgresses
                .Where(p => p.EnrollmentId == enrollment.Id)
                .Select(p => p.LessonId)
                .ToList();

            var assessments = db.Assessments
                .Where(a => a.CourseModuleId == module.Id && a.IsPublished)
                .OrderBy(a => a.DueDate)
                .ToList();
            var mySubmissions = db.Submissions
                .Where(s => s.StudentId == CurrentUserId && s.Assessment.CourseModuleId == module.Id)
                .ToList();

            ViewBag.EnrollmentId = enrollment.Id;
            ViewBag.CompletedLessonIds = completedLessonIds;
            ViewBag.Assessments = assessments;
            ViewBag.MySubmissions = mySubmissions;
            return View(module);
        }

        public ActionResult Assessments()
        {
            var qualificationIds = db.Enrollments
                .Where(e => e.StudentId == CurrentUserId)
                .Select(e => e.QualificationId)
                .ToList();

            var assessments = db.Assessments
                .Where(a => a.IsPublished && qualificationIds.Contains(a.CourseModule.QualificationId))
                .OrderBy(a => a.DueDate)
                .ToList();

            var mySubmissions = db.Submissions
                .Where(s => s.StudentId == CurrentUserId)
                .ToDictionary(s => s.AssessmentId);

            ViewBag.MySubmissions = mySubmissions;
            return View(assessments);
        }

        public ActionResult Assessment(int id)
        {
            var assessment = db.Assessments.Find(id);
            if (assessment == null || !assessment.IsPublished)
            {
                return HttpNotFound();
            }

            var enrolled = db.Enrollments.Any(e => e.StudentId == CurrentUserId && e.QualificationId == assessment.CourseModule.QualificationId);
            if (!enrolled)
            {
                return new HttpStatusCodeResult(403, "You are not enrolled in this qualification.");
            }

            var submission = db.Submissions.SingleOrDefault(s => s.AssessmentId == id && s.StudentId == CurrentUserId);

            ViewBag.Assessment = assessment;
            ViewBag.Submission = submission;
            return View(new SubmissionCreateViewModel { TextResponse = submission?.TextResponse });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Submit(int assessmentId, SubmissionCreateViewModel model)
        {
            var assessment = db.Assessments.Find(assessmentId);
            if (assessment == null || !assessment.IsPublished)
            {
                return HttpNotFound();
            }

            var enrolled = db.Enrollments.Any(e => e.StudentId == CurrentUserId && e.QualificationId == assessment.CourseModule.QualificationId);
            if (!enrolled)
            {
                return new HttpStatusCodeResult(403, "You are not enrolled in this qualification.");
            }

            // if the student attached a file, check it and save it to disk
            string filePath = null;
            if (model.Attachment != null && model.Attachment.ContentLength > 0)
            {
                if (model.Attachment.ContentLength > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(model.Attachment), "That file is larger than 10 MB.");
                    ViewBag.Assessment = assessment;
                    ViewBag.Submission = db.Submissions.SingleOrDefault(s => s.AssessmentId == assessmentId && s.StudentId == CurrentUserId);
                    return View("Assessment", model);
                }

                var extension = Path.GetExtension(model.Attachment.FileName).ToLowerInvariant();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".pdf" && extension != ".doc" && extension != ".docx")
                {
                    ModelState.AddModelError(nameof(model.Attachment), "Only PDF, Word, JPG or PNG files are accepted.");
                    ViewBag.Assessment = assessment;
                    ViewBag.Submission = db.Submissions.SingleOrDefault(s => s.AssessmentId == assessmentId && s.StudentId == CurrentUserId);
                    return View("Assessment", model);
                }

                var folder = Server.MapPath("~/Uploads/Submissions/" + CurrentUserId);
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString("N") + extension;
                model.Attachment.SaveAs(Path.Combine(folder, fileName));

                filePath = "~/Uploads/Submissions/" + CurrentUserId + "/" + fileName;
            }

            var submission = db.Submissions.SingleOrDefault(s => s.AssessmentId == assessmentId && s.StudentId == CurrentUserId);
            if (submission == null)
            {
                submission = new Submission { AssessmentId = assessmentId, StudentId = CurrentUserId };
                db.Submissions.Add(submission);
            }

            submission.TextResponse = model.TextResponse;
            if (filePath != null)
            {
                submission.FilePath = filePath;
            }
            submission.SubmittedOn = DateTime.UtcNow;

            // A new/updated submission goes back to Submitted - staff re-grades it if it was graded before.
            submission.Status = SubmissionStatus.Submitted;
            submission.Score = null;
            submission.Feedback = null;
            submission.GradedOn = null;
            submission.GradedByUserId = null;

            db.SaveChanges();

            TempData["Message"] = "Submission received.";
            return RedirectToAction("Assessment", new { id = assessmentId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CompleteLesson(int lessonId, int enrollmentId)
        {
            var enrollment = db.Enrollments.Find(enrollmentId);
            if (enrollment == null || enrollment.StudentId != CurrentUserId)
            {
                return new HttpStatusCodeResult(403);
            }

            var alreadyDone = db.LessonProgresses.Any(p => p.EnrollmentId == enrollmentId && p.LessonId == lessonId);
            if (!alreadyDone)
            {
                db.LessonProgresses.Add(new LessonProgress { EnrollmentId = enrollmentId, LessonId = lessonId });
                db.SaveChanges();
            }

            var lesson = db.Lessons.Find(lessonId);
            return RedirectToAction("Module", new { id = lesson.CourseModuleId });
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
