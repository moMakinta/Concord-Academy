using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ConcordAcademy.Models;
using ConcordAcademy.Services;

namespace ConcordAcademy.Controllers
{
    // The admissions application form (concordacademy.co.za/applications/apply/), plus the
    // staff screens Student Affairs uses to review what comes in.
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        [AllowAnonymous]
        public ActionResult Apply()
        {
            return View(new ApplicationCreateViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Apply(ApplicationCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // every applicant gets their own folder, named from a fresh guid rather than
            // anything personal, so the files can't be guessed from the URL
            var folderName = Guid.NewGuid().ToString("N");

            var idCopyPath = SaveApplicationFile(model.CertifiedIdCopy, folderName, "id-copy");
            if (idCopyPath == null)
            {
                ModelState.AddModelError(nameof(model.CertifiedIdCopy), "Please attach your certified ID copy (PDF, JPG, PNG, DOC or DOCX, max 5 MB).");
            }

            var certificatesPath = SaveApplicationFile(model.CertifiedCertificates, folderName, "certificates");
            if (certificatesPath == null)
            {
                ModelState.AddModelError(nameof(model.CertifiedCertificates), "Please attach your certified certificates (PDF, JPG, PNG, DOC or DOCX, max 5 MB).");
            }

            var cvPath = SaveApplicationFile(model.Cv, folderName, "cv");
            if (cvPath == null)
            {
                ModelState.AddModelError(nameof(model.Cv), "Please attach your CV (PDF, JPG, PNG, DOC or DOCX, max 5 MB).");
            }

            var motivationalLetterPath = SaveApplicationFile(model.MotivationalLetter, folderName, "motivational-letter");
            if (motivationalLetterPath == null)
            {
                ModelState.AddModelError(nameof(model.MotivationalLetter), "Please attach your motivational letter (PDF, JPG, PNG, DOC or DOCX, max 5 MB).");
            }

            // proof of payment is optional, so only report an error if a file was actually given and rejected
            string proofOfPaymentPath = null;
            if (model.ProofOfPayment != null && model.ProofOfPayment.ContentLength > 0)
            {
                proofOfPaymentPath = SaveApplicationFile(model.ProofOfPayment, folderName, "proof-of-payment");
                if (proofOfPaymentPath == null)
                {
                    ModelState.AddModelError(nameof(model.ProofOfPayment), "That file could not be accepted (PDF, JPG, PNG, DOC or DOCX, max 5 MB).");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var application = new Application
            {
                FullNames = model.FullNames,
                Surname = model.Surname,
                IdNumber = model.IdNumber,
                PassportNumber = model.PassportNumber,
                DateOfBirth = model.DateOfBirth.Value,
                Email = model.Email,
                CellphoneNumber = model.CellphoneNumber,
                WhatsAppNumber = model.WhatsAppNumber,
                PhysicalAddress = model.PhysicalAddress,
                City = model.City,
                Province = model.Province,
                Gender = model.Gender,
                IsInternational = model.IsInternational.Value,
                CountryOfCitizenship = model.CountryOfCitizenship,
                SocioEconomicStatus = model.SocioEconomicStatus,
                NeedsAccommodation = model.NeedsAccommodation.Value,
                InterestedInStudentHeroLoan = model.InterestedInStudentHeroLoan,
                ApplicationReferenceNumber = model.ApplicationReferenceNumber,

                NextOfKinFullNames = model.NextOfKinFullNames,
                NextOfKinSurname = model.NextOfKinSurname,
                NextOfKinRelationship = model.NextOfKinRelationship,
                NextOfKinEmail = model.NextOfKinEmail,
                NextOfKinCellphone = model.NextOfKinCellphone,

                HighSchoolName = model.HighSchoolName,
                HighestGradePassed = model.HighestGradePassed,
                SchoolYearPassed = model.SchoolYearPassed.Value,
                TertiaryInstitutionName = model.TertiaryInstitutionName,
                HighestQualification = model.HighestQualification,
                TertiaryYearPassed = model.TertiaryYearPassed,

                QualificationChoice = model.QualificationChoice,
                EnrolFor = model.EnrolFor,
                EnrolmentYear = model.EnrolmentYear.Value,
                LearningProgramme = model.LearningProgramme,
                Tuition = model.Tuition,

                CertifiedIdCopyPath = idCopyPath,
                CertifiedCertificatesPath = certificatesPath,
                CvPath = cvPath,
                MotivationalLetterPath = motivationalLetterPath,
                ProofOfPaymentPath = proofOfPaymentPath,

                PopiConsent = model.PopiConsent,
                Status = ApplicationStatus.Pending
            };

            db.Applications.Add(application);
            db.SaveChanges();

            GoogleSheetsSyncService.SyncApplication(Server, application);

            return RedirectToAction("Submitted", new { id = application.Id });
        }

        [AllowAnonymous]
        public ActionResult Submitted(int id)
        {
            var application = db.Applications.Find(id);
            if (application == null)
            {
                return HttpNotFound();
            }

            return View(application);
        }

        [Authorize(Roles = Roles.StudentAffairs)]
        public ActionResult Index()
        {
            var applications = db.Applications
                .OrderByDescending(a => a.SubmittedOn)
                .ToList();

            return View(applications);
        }

        [Authorize(Roles = Roles.StudentAffairs)]
        public ActionResult Review(int id)
        {
            var application = db.Applications.Find(id);
            if (application == null)
            {
                return HttpNotFound();
            }

            return View(application);
        }

        [HttpPost]
        [Authorize(Roles = Roles.StudentAffairs)]
        [ValidateAntiForgeryToken]
        public ActionResult SetStatus(int id, ApplicationStatus status, string reviewNotes)
        {
            var application = db.Applications.Find(id);
            if (application == null)
            {
                return HttpNotFound();
            }

            application.Status = status;
            application.ReviewNotes = reviewNotes;
            application.ReviewedByUserId = User.Identity.GetUserId();
            application.ReviewedOn = DateTime.UtcNow;
            db.SaveChanges();

            TempData["Message"] = "Application updated.";
            return RedirectToAction("Review", new { id });
        }

        // Saves one of the application's required files under ~/Uploads/Applications/{folderName}/{label}{ext}.
        // Returns the web-relative path, or null if the file was missing, too large, or the wrong type.
        private string SaveApplicationFile(System.Web.HttpPostedFileBase file, string folderName, string label)
        {
            if (file == null || file.ContentLength == 0)
            {
                return null;
            }

            if (file.ContentLength > 5 * 1024 * 1024)
            {
                return null;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension != ".pdf" && extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".doc" && extension != ".docx")
            {
                return null;
            }

            var folder = Server.MapPath("~/Uploads/Applications/" + folderName);
            Directory.CreateDirectory(folder);

            var fileName = label + extension;
            file.SaveAs(Path.Combine(folder, fileName));

            return "~/Uploads/Applications/" + folderName + "/" + fileName;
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
