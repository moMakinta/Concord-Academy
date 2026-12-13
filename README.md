# Concord Hospitality Academy

An ASP.NET MVC rebuild of [Concord Hospitality Academy](https://concordacademy.co.za)'s public website, plus an admissions and student-management system built on top of it. The public site is a pixel-level match to the live site (same CSS, markup, images, copy); the admissions pipeline and student portal are a from-scratch build on ASP.NET Identity and Entity Framework.

**Status: actively being built.** The public site and the admissions application flow are complete and working end to end. The student portal and sign-in are the current focus — see [Roadmap](#roadmap) below.

## What's working now

- **Full public site** — Home, Why Us, Qualifications, Admissions, Student Affairs, Leadership, Donations, Contact — rebuilt to match the live site's exact CSS, typography, images and markup.
- **Qualifications catalogue** — all 6 QCTO-accredited occupational certificates (with real SAQA IDs, NQF levels, and knowledge/practical/work-experience credit splits) and 10 Highfield International qualifications, driven from the database.
- **Online admissions application** — a full multi-section enrolment form (personal details, next of kin, academic background, enrolment info, required document uploads, POPIA consent), with server-side validation and a 20MB upload limit per document.
- **Live Google Sheets sync** — application, portfolio, and student-record submissions mirror automatically into the academy's existing Google Sheet via the Sheets API, so staff don't have to change their current workflow.
- **EF Code-First schema** — versioned migrations plus a generated raw SQL script (`ConcordAcademy/Scripts/Sql/ConcordAcademyLms-schema.sql`) for standing up the database without Visual Studio.

## Roadmap

- [ ] **Student portal** — sign-in, assessments, submissions, marks, and portfolio uploads for enrolled students. The models, controllers, and routes exist; this is being actively reworked and restyled to match the rest of the site.
- [ ] **Staff dashboard** — application review/approval, student record management, and assessment marking, styled to match the new design system.
- [ ] Qualification detail pages with the full module-by-module curriculum breakdown.

## Tech stack

ASP.NET MVC 5 (.NET Framework 4.7.2) &middot; Entity Framework 6 (Code-First migrations) &middot; ASP.NET Identity + OWIN cookie authentication &middot; Google Sheets API v4 &middot; SQL Server LocalDB

## Running locally

Requires SQL Server LocalDB and IIS Express.

```powershell
./run-dev.ps1
```

The database is created and seeded automatically on first run via EF migrations — no manual setup needed.
