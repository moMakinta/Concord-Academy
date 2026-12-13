namespace ConcordAcademy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddApplications : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Applications",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FullNames = c.String(nullable: false, maxLength: 100),
                        Surname = c.String(nullable: false, maxLength: 100),
                        IdNumber = c.String(maxLength: 20),
                        PassportNumber = c.String(maxLength: 20),
                        DateOfBirth = c.DateTime(nullable: false),
                        Email = c.String(nullable: false, maxLength: 256),
                        CellphoneNumber = c.String(nullable: false, maxLength: 20),
                        WhatsAppNumber = c.String(nullable: false, maxLength: 20),
                        PhysicalAddress = c.String(nullable: false, maxLength: 250),
                        City = c.String(nullable: false, maxLength: 100),
                        Province = c.String(nullable: false, maxLength: 50),
                        Gender = c.String(nullable: false, maxLength: 20),
                        IsInternational = c.Boolean(nullable: false),
                        CountryOfCitizenship = c.String(nullable: false, maxLength: 100),
                        SocioEconomicStatus = c.String(maxLength: 20),
                        NeedsAccommodation = c.Boolean(nullable: false),
                        InterestedInStudentHeroLoan = c.Boolean(nullable: false),
                        ApplicationReferenceNumber = c.String(maxLength: 50),
                        NextOfKinFullNames = c.String(nullable: false, maxLength: 100),
                        NextOfKinSurname = c.String(nullable: false, maxLength: 100),
                        NextOfKinRelationship = c.String(nullable: false, maxLength: 50),
                        NextOfKinEmail = c.String(nullable: false, maxLength: 256),
                        NextOfKinCellphone = c.String(nullable: false, maxLength: 20),
                        HighSchoolName = c.String(nullable: false, maxLength: 150),
                        HighestGradePassed = c.String(nullable: false, maxLength: 20),
                        SchoolYearPassed = c.Int(nullable: false),
                        TertiaryInstitutionName = c.String(maxLength: 150),
                        HighestQualification = c.String(nullable: false, maxLength: 100),
                        TertiaryYearPassed = c.Int(),
                        QualificationChoice = c.String(nullable: false, maxLength: 150),
                        EnrolFor = c.String(nullable: false, maxLength: 20),
                        EnrolmentYear = c.Int(nullable: false),
                        LearningProgramme = c.String(nullable: false, maxLength: 50),
                        Tuition = c.String(nullable: false, maxLength: 50),
                        CertifiedIdCopyPath = c.String(nullable: false),
                        CertifiedCertificatesPath = c.String(nullable: false),
                        CvPath = c.String(nullable: false),
                        MotivationalLetterPath = c.String(nullable: false),
                        ProofOfPaymentPath = c.String(),
                        PopiConsent = c.Boolean(nullable: false),
                        SubmittedOn = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        ReviewedByUserId = c.String(),
                        ReviewedOn = c.DateTime(),
                        ReviewNotes = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Applications");
        }
    }
}
