using System;
using System.Data.Entity.Migrations;
using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using ConcordAcademy.Models;

namespace ConcordAcademy.Migrations
{
    // Code-First Migrations configuration. Schema changes from here on go through
    // Add-Migration / Update-Database (or the equivalent `migrate.exe` / MigrateDatabaseToLatestVersion
    // initializer used in Global.asax.cs) instead of dropping the database.
    public sealed class Configuration : DbMigrationsConfiguration<ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        // Runs once, the first time the InitialCreate migration is applied to an empty
        // database. Guarded so it is safe to run again against a database that already
        // has data (e.g. after a later migration is added and applied).
        protected override void Seed(ApplicationDbContext context)
        {
            if (context.Qualifications.Any())
            {
                return;
            }

            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

            foreach (var roleName in new[] { Roles.Student, Roles.StudentAffairs })
            {
                if (!roleManager.RoleExists(roleName))
                {
                    roleManager.Create(new IdentityRole(roleName));
                }
            }

            var staff = new ApplicationUser
            {
                UserName = "affairs@concordacademy.co.za",
                Email = "affairs@concordacademy.co.za",
                EmailConfirmed = true,
                FullName = "Student Affairs Office",
                IsActive = true
            };
            userManager.Create(staff, "Concord#2027");
            userManager.AddToRole(staff.Id, Roles.StudentAffairs);

            var chef = Create(context, AwardingBody.QCTO, "Occupational Certificate: Chef", "chef", "NQF Level 5",
                "101697", 558, 36, 148, 140, 270,
                "The academy's flagship three-year qualification, taking a student from fundamental kitchen skills through to running a professional kitchen. Combines classroom theory, practical cookery in the training kitchen, and Workplace Experiential Learning placements with partner hotels, lodges and restaurants.");

            var cook = Create(context, AwardingBody.QCTO, "Occupational Certificate: Cook", "cook", "NQF Level 4",
                "102296", 184, 24, 57, 48, 79,
                "A two-year occupational certificate covering professional cookery methods, kitchen hygiene and food safety, and a structured work experience component in a commercial kitchen.");

            Create(context, AwardingBody.QCTO, "Occupational Certificate: Food Handler", "food-handler", "NQF Level 2",
                "110644", 32, 6, 17, 10, 5,
                "A six-month entry qualification in safe food handling, personal hygiene and basic food preparation - the shortest route into the industry and a stepping stone to Cook and Chef.");

            Create(context, AwardingBody.QCTO, "Intermediate Occupational Certificate: Baking and Confectionery Operator", "baking-confectionery-operator", "NQF Level 3",
                "121147", 123, 12, 38, 47, 38,
                "Twelve months of bakery and confectionery production, covering dough and batter work, baking science, confectionery finishing and small-batch commercial production.");

            Create(context, AwardingBody.QCTO, "Intermediate Occupational Certificate: Food and Beverage Process Machine Operator", "food-beverage-process-machine-operator", "NQF Level 3",
                "121149", 123, 12, 38, 47, 38,
                "Operation and basic maintenance of food and beverage processing machinery in a commercial production environment, with supervised work experience.");

            Create(context, AwardingBody.QCTO, "Intermediate Occupational Certificate: Food and Beverage Packaging Operator", "food-beverage-packaging-operator", "NQF Level 3",
                "121148", 123, 12, 38, 47, 38,
                "Packaging line operation for food and beverage products, covering hygiene standards, packaging machinery and quality control, with supervised work experience.");

            Create(context, AwardingBody.Highfield, "International Award in HACCP for Catering", "haccp-for-catering", "Highfield Level 2",
                null, null, null, null, null, null,
                "An internationally recognised short qualification in Hazard Analysis and Critical Control Points, built for catering environments and valued by employers at home and abroad.");

            Create(context, AwardingBody.Highfield, "Diploma for Professional Chefs", "diploma-professional-chefs", "Highfield Level 3",
                null, null, null, null, null, null,
                "An internationally awarded diploma for students progressing toward head-chef level, run alongside the academy's QCTO kitchen training.");

            Create(context, AwardingBody.Highfield, "Diploma for Patisserie, Confectionery and Baking", "diploma-patisserie-confectionery-baking", "Highfield Level 3",
                null, null, null, null, null, null,
                "An internationally awarded diploma in patisserie, confectionery and baking technique, recognised by employers outside South Africa.");

            Create(context, AwardingBody.Highfield, "Award in Barista Skills", "award-barista-skills", "Highfield Level 2",
                null, null, null, null, null, null,
                "A short, practical qualification in espresso-based beverage preparation and front-of-house coffee service.");

            Create(context, AwardingBody.Highfield, "International Award in Food Safety", "international-award-food-safety", "Highfield Level 2",
                null, null, null, null, null, null,
                "Foundational international food safety training, a prerequisite for most kitchen placements the academy arranges.");

            context.SaveChanges();

            // Build out a real curriculum for the flagship Chef qualification so the LMS has working content.
            var foundations = AddModule(context, chef, "Kitchen Foundations", ModuleType.Knowledge, 1,
                "Kitchen organisation, brigade structure, knife skills and food safety fundamentals.");
            AddLesson(context, foundations, "Welcome to the Professional Kitchen", 1, 15,
                "An introduction to the training kitchen, the brigade de cuisine, and what is expected of you on your first day on section.");
            AddLesson(context, foundations, "Knife Skills and Mise en Place", 2, 40,
                "Classic cuts (julienne, brunoise, chiffonade), knife care, and building a mise en place station before service.");
            AddLesson(context, foundations, "Food Safety and HACCP Basics", 3, 30,
                "Temperature danger zones, cross-contamination control, and the HACCP principles examined further in the Highfield food safety award.");

            var stocks = AddModule(context, chef, "Stocks, Sauces and Soups", ModuleType.Practical, 2,
                "The five mother sauces and the stocks that underpin them.");
            AddLesson(context, stocks, "Classical Stocks", 1, 45,
                "White and brown stocks, fish fumet, and vegetable stock - ratios, skimming and reduction.");
            AddLesson(context, stocks, "The Five Mother Sauces", 2, 60,
                "Béchamel, velouté, espagnole, hollandaise and tomato, plus their common daughter sauces.");

            var wel = AddModule(context, chef, "Workplace Experiential Learning", ModuleType.WorkExperience, 3,
                "Supervised placement hours with partner kitchens, logged and signed off by your workplace supervisor and Student Affairs.");
            AddLesson(context, wel, "Preparing for Placement", 1, 20,
                "What to expect from your first placement block, placement logbooks, and who to contact if something goes wrong on site.");

            var cookFoundations = AddModule(context, cook, "Professional Cookery Methods", ModuleType.Knowledge, 1,
                "Core cookery methods used across hot and cold kitchen sections.");
            AddLesson(context, cookFoundations, "Dry and Moist Heat Methods", 1, 35,
                "Roasting, grilling, poaching, braising and steaming, and when to use each.");

            var knifeSkillsAssessment = new Assessment
            {
                CourseModuleId = foundations.Id,
                Title = "Knife Skills Practical",
                Instructions = "Demonstrate julienne, brunoise and chiffonade cuts on the vegetables provided. Submit a photo of your finished mise en place, plus a short written reflection on your knife care routine.",
                AssessmentType = AssessmentType.Practical,
                DueDate = new DateTime(2026, 2, 15),
                MaxScore = 50,
                IsPublished = true
            };
            context.Assessments.Add(knifeSkillsAssessment);

            context.Assessments.Add(new Assessment
            {
                CourseModuleId = stocks.Id,
                Title = "Mother Sauces Written Test",
                Instructions = "In 400-600 words, describe the five mother sauces, their base ingredients, and one daughter sauce derived from each.",
                AssessmentType = AssessmentType.Written,
                DueDate = new DateTime(2026, 3, 1),
                MaxScore = 100,
                IsPublished = true
            });

            context.SaveChanges();

            // Demo students with enrolments, progress and portfolios so the portal has something to show.
            var thandi = CreateStudent(userManager, "thandi.m@concordacademy.co.za", "Thandi Mahlangu", "CA2025-014", "January 2025", "Concord#2027");
            var sipho = CreateStudent(userManager, "sipho.n@concordacademy.co.za", "Sipho Ndlovu", "CA2025-031", "January 2025", "Concord#2027");

            var thandiEnrollment = new Enrollment { StudentId = thandi.Id, QualificationId = chef.Id, EnrolledOn = new DateTime(2025, 1, 20), Status = EnrollmentStatus.Active, ExpectedCompletion = new DateTime(2028, 1, 20) };
            context.Enrollments.Add(thandiEnrollment);

            var siphoEnrollment = new Enrollment { StudentId = sipho.Id, QualificationId = cook.Id, EnrolledOn = new DateTime(2025, 1, 20), Status = EnrollmentStatus.Active, ExpectedCompletion = new DateTime(2027, 1, 20) };
            context.Enrollments.Add(siphoEnrollment);

            context.SaveChanges();

            foreach (var lesson in context.Lessons.Where(l => l.CourseModule.QualificationId == chef.Id && l.Order == 1))
            {
                context.LessonProgresses.Add(new LessonProgress { EnrollmentId = thandiEnrollment.Id, LessonId = lesson.Id, CompletedOn = DateTime.UtcNow.AddDays(-20) });
            }

            context.Submissions.Add(new Submission
            {
                AssessmentId = knifeSkillsAssessment.Id,
                StudentId = thandi.Id,
                TextResponse = "I keep my knives honed before every service and store them edge-up in a roll. Photo of my brunoise and julienne mise en place attached.",
                SubmittedOn = DateTime.UtcNow.AddDays(-5),
                Status = SubmissionStatus.Graded,
                Score = 46,
                Feedback = "Clean, even cuts throughout. Watch your brunoise consistency under time pressure - a couple of pieces ran slightly large.",
                GradedOn = DateTime.UtcNow.AddDays(-3),
                GradedByUserId = staff.Id
            });

            context.PortfolioItems.Add(new PortfolioItem
            {
                StudentId = thandi.Id,
                Category = PortfolioCategory.Coursework,
                Title = "Three-Course Tasting Menu — Term 2 Practical Assessment",
                Description = "Seared trout with beurre blanc, slow-braised lamb shank, and a deconstructed malva pudding, plated for the term 2 practical exam.",
                DateAchieved = new DateTime(2025, 6, 12),
                IsPublic = true
            });

            context.PortfolioItems.Add(new PortfolioItem
            {
                StudentId = thandi.Id,
                Category = PortfolioCategory.Certification,
                Title = "International Award in Food Safety",
                IssuingOrganisation = "Highfield International",
                Description = "Completed as a prerequisite to the first Workplace Experiential Learning placement block.",
                DateAchieved = new DateTime(2025, 3, 3),
                IsPublic = true,
                AddedByStaff = true
            });

            context.PlacementRecords.Add(new PlacementRecord
            {
                StudentId = thandi.Id,
                EmployerName = "Settlers Valley Lodge",
                Location = "Local — Limpopo",
                RoleTitle = "Kitchen Trainee",
                StartDate = new DateTime(2025, 7, 1),
                EndDate = new DateTime(2025, 9, 1),
                Status = PlacementStatus.Completed,
                Supervisor = "Head Chef R. Botha",
                Notes = "First W.E.L block. Strong performance on the pass; recommended for the 2026 USA J1 placement shortlist.",
                RecordedByUserId = staff.Id
            });

            context.SaveChanges();
        }

        private static Qualification Create(ApplicationDbContext context, AwardingBody body, string title, string slug, string level,
            string saqaId, int? credits, int? durationMonths, int? knowledge, int? practical, int? workExperience, string summary)
        {
            var qualification = new Qualification
            {
                Title = title,
                Slug = slug,
                AwardingBody = body,
                QualificationLevel = level,
                SaqaId = saqaId,
                Credits = credits,
                DurationMonths = durationMonths,
                KnowledgeCredits = knowledge,
                PracticalCredits = practical,
                WorkExperienceCredits = workExperience,
                Summary = summary,
                IsPublished = true
            };
            context.Qualifications.Add(qualification);
            return qualification;
        }

        private static CourseModule AddModule(ApplicationDbContext context, Qualification qualification, string title, ModuleType type, int order, string description)
        {
            var module = new CourseModule
            {
                QualificationId = qualification.Id,
                Title = title,
                ModuleType = type,
                Order = order,
                Description = description
            };
            context.CourseModules.Add(module);
            context.SaveChanges();
            return module;
        }

        private static void AddLesson(ApplicationDbContext context, CourseModule module, string title, int order, int durationMinutes, string content)
        {
            context.Lessons.Add(new Lesson
            {
                CourseModuleId = module.Id,
                Title = title,
                Order = order,
                DurationMinutes = durationMinutes,
                Content = content
            });
        }

        private static ApplicationUser CreateStudent(UserManager<ApplicationUser> userManager, string email, string fullName, string studentNumber, string cohort, string password)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                StudentNumber = studentNumber,
                Cohort = cohort,
                IsActive = true
            };
            userManager.Create(user, password);
            userManager.AddToRole(user.Id, Roles.Student);
            return user;
        }
    }
}
