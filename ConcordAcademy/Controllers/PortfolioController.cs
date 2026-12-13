using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ConcordAcademy.Models;
using ConcordAcademy.Services;

namespace ConcordAcademy.Controllers
{
    public class PortfolioController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        private string CurrentUserId => User.Identity.GetUserId();

        [Authorize(Roles = Roles.Student)]
        public ActionResult Mine()
        {
            var items = db.PortfolioItems
                .Where(p => p.StudentId == CurrentUserId)
                .OrderByDescending(p => p.DateAchieved)
                .ToList();

            var placements = db.PlacementRecords
                .Where(p => p.StudentId == CurrentUserId)
                .OrderByDescending(p => p.StartDate)
                .ToList();

            ViewBag.Placements = placements;
            ViewBag.StudentNumber = db.Users.Find(CurrentUserId)?.StudentNumber;
            return View(items);
        }

        [Authorize(Roles = Roles.Student)]
        public ActionResult Add()
        {
            return View(new PortfolioItemCreateViewModel());
        }

        [HttpPost]
        [Authorize(Roles = Roles.Student)]
        [ValidateAntiForgeryToken]
        public ActionResult Add(PortfolioItemCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // if the student attached a photo or certificate, check it and save it to disk
            string filePath = null;
            if (model.Attachment != null && model.Attachment.ContentLength > 0)
            {
                if (model.Attachment.ContentLength > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(model.Attachment), "That file is larger than 5 MB.");
                    return View(model);
                }

                var extension = Path.GetExtension(model.Attachment.FileName).ToLowerInvariant();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".pdf")
                {
                    ModelState.AddModelError(nameof(model.Attachment), "Only JPG, PNG or PDF files are accepted.");
                    return View(model);
                }

                var folder = Server.MapPath("~/Uploads/Portfolio/" + CurrentUserId);
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString("N") + extension;
                model.Attachment.SaveAs(Path.Combine(folder, fileName));

                filePath = "~/Uploads/Portfolio/" + CurrentUserId + "/" + fileName;
            }

            var item = new PortfolioItem
            {
                StudentId = CurrentUserId,
                Category = model.Category,
                Title = model.Title,
                Description = model.Description,
                IssuingOrganisation = model.IssuingOrganisation,
                DateAchieved = model.DateAchieved,
                IsPublic = model.IsPublic,
                FilePath = filePath,
                AddedByStaff = false
            };
            db.PortfolioItems.Add(item);
            db.SaveChanges();

            var student = db.Users.Find(CurrentUserId);
            GoogleSheetsSyncService.SyncPortfolioItem(Server, item, student.StudentNumber, student.FullName);

            TempData["Message"] = "Added to your portfolio.";
            return RedirectToAction("Mine");
        }

        [HttpPost]
        [Authorize(Roles = Roles.Student)]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var item = db.PortfolioItems.Find(id);
            if (item == null || item.StudentId != CurrentUserId)
            {
                return new HttpStatusCodeResult(403);
            }

            db.PortfolioItems.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Mine");
        }

        // Public, read-only portfolio page - the link a graduate can share with an employer.
        [AllowAnonymous]
        public ActionResult Public(string studentNumber)
        {
            var student = db.Users.SingleOrDefault(u => u.StudentNumber == studentNumber);
            if (student == null)
            {
                return HttpNotFound();
            }

            var items = db.PortfolioItems
                .Where(p => p.StudentId == student.Id && p.IsPublic)
                .OrderByDescending(p => p.DateAchieved)
                .ToList();

            var placements = db.PlacementRecords
                .Where(p => p.StudentId == student.Id && p.Status != PlacementStatus.Scheduled)
                .OrderByDescending(p => p.StartDate)
                .ToList();

            var enrollments = db.Enrollments
                .Where(e => e.StudentId == student.Id)
                .ToList();

            ViewBag.Student = student;
            ViewBag.Placements = placements;
            ViewBag.Enrollments = enrollments;
            return View(items);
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
