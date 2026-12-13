using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;

namespace ConcordAcademy.Services
{
    // Best-effort mirror of three records into the academy's existing admin Google Sheet
    // (one tab each: Applications, Portfolio, Students). The SQL database is always the
    // real source of truth - every method here swallows its own errors so a Google API
    // problem (network, auth, a renamed tab) never blocks the real save that already happened.
    public static class GoogleSheetsSyncService
    {
        public static void SyncApplication(HttpServerUtilityBase server, Models.Application application)
        {
            try
            {
                var spreadsheetId = ConfigurationManager.AppSettings["GoogleSheets:SpreadsheetId"];
                var keyPath = server.MapPath(ConfigurationManager.AppSettings["GoogleSheets:CredentialPath"]);

                GoogleCredential credential;
                using (var stream = new FileStream(keyPath, FileMode.Open, FileAccess.Read))
                {
                    credential = GoogleCredential.FromStream(stream).CreateScoped(SheetsService.Scope.Spreadsheets);
                }

                var service = new SheetsService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "ConcordAcademy LMS"
                });

                var row = new List<object>
                {
                    application.SubmittedOn.ToString("yyyy-MM-dd HH:mm"),
                    application.FullNames,
                    application.Surname,
                    application.Email,
                    application.CellphoneNumber,
                    application.QualificationChoice,
                    application.EnrolFor,
                    application.EnrolmentYear,
                    application.LearningProgramme,
                    application.Tuition,
                    application.Status.ToString()
                };

                var valueRange = new ValueRange { Values = new List<IList<object>> { row } };
                var appendRequest = service.Spreadsheets.Values.Append(valueRange, spreadsheetId, "Applications!A:A");
                appendRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.RAW;
                appendRequest.Execute();
            }
            catch
            {
                // sheet mirror only - the application is already safely saved in the database
            }
        }

        public static void SyncPortfolioItem(HttpServerUtilityBase server, Models.PortfolioItem item, string studentNumber, string studentName)
        {
            try
            {
                var spreadsheetId = ConfigurationManager.AppSettings["GoogleSheets:SpreadsheetId"];
                var keyPath = server.MapPath(ConfigurationManager.AppSettings["GoogleSheets:CredentialPath"]);

                GoogleCredential credential;
                using (var stream = new FileStream(keyPath, FileMode.Open, FileAccess.Read))
                {
                    credential = GoogleCredential.FromStream(stream).CreateScoped(SheetsService.Scope.Spreadsheets);
                }

                var service = new SheetsService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "ConcordAcademy LMS"
                });

                var row = new List<object>
                {
                    studentNumber,
                    studentName,
                    item.Category.ToString(),
                    item.Title,
                    item.DateAchieved.HasValue ? item.DateAchieved.Value.ToString("yyyy-MM-dd") : "",
                    string.IsNullOrEmpty(item.FilePath) ? "No" : "Yes"
                };

                var valueRange = new ValueRange { Values = new List<IList<object>> { row } };
                var appendRequest = service.Spreadsheets.Values.Append(valueRange, spreadsheetId, "Portfolio!A:A");
                appendRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.RAW;
                appendRequest.Execute();
            }
            catch
            {
                // sheet mirror only - the portfolio item is already safely saved in the database
            }
        }

        public static void SyncStudent(HttpServerUtilityBase server, Models.ApplicationUser student)
        {
            try
            {
                var spreadsheetId = ConfigurationManager.AppSettings["GoogleSheets:SpreadsheetId"];
                var keyPath = server.MapPath(ConfigurationManager.AppSettings["GoogleSheets:CredentialPath"]);

                GoogleCredential credential;
                using (var stream = new FileStream(keyPath, FileMode.Open, FileAccess.Read))
                {
                    credential = GoogleCredential.FromStream(stream).CreateScoped(SheetsService.Scope.Spreadsheets);
                }

                var service = new SheetsService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "ConcordAcademy LMS"
                });

                var row = new List<object>
                {
                    student.StudentNumber,
                    student.FullName,
                    student.Email,
                    student.Cohort,
                    student.CreatedOn.ToString("yyyy-MM-dd")
                };

                var valueRange = new ValueRange { Values = new List<IList<object>> { row } };
                var appendRequest = service.Spreadsheets.Values.Append(valueRange, spreadsheetId, "Students!A:A");
                appendRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.RAW;
                appendRequest.Execute();
            }
            catch
            {
                // sheet mirror only - the student account is already safely saved in the database
            }
        }
    }
}
