namespace ConcordAcademy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAssessments : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Assessments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CourseModuleId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 150),
                        Instructions = c.String(),
                        AssessmentType = c.Int(nullable: false),
                        DueDate = c.DateTime(),
                        MaxScore = c.Int(nullable: false),
                        IsPublished = c.Boolean(nullable: false),
                        CreatedOn = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CourseModules", t => t.CourseModuleId, cascadeDelete: true)
                .Index(t => t.CourseModuleId);
            
            CreateTable(
                "dbo.Submissions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AssessmentId = c.Int(nullable: false),
                        StudentId = c.String(nullable: false, maxLength: 128),
                        TextResponse = c.String(),
                        FilePath = c.String(),
                        SubmittedOn = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        Score = c.Int(),
                        Feedback = c.String(),
                        GradedOn = c.DateTime(),
                        GradedByUserId = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Assessments", t => t.AssessmentId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.StudentId)
                .Index(t => t.AssessmentId)
                .Index(t => t.StudentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Submissions", "StudentId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Submissions", "AssessmentId", "dbo.Assessments");
            DropForeignKey("dbo.Assessments", "CourseModuleId", "dbo.CourseModules");
            DropIndex("dbo.Submissions", new[] { "StudentId" });
            DropIndex("dbo.Submissions", new[] { "AssessmentId" });
            DropIndex("dbo.Assessments", new[] { "CourseModuleId" });
            DropTable("dbo.Submissions");
            DropTable("dbo.Assessments");
        }
    }
}
