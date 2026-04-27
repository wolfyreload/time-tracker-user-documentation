using Microsoft.EntityFrameworkCore;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business.Test;

public class CaptureHelperTests
{
    private TrackerDBContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<TrackerDBContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new TrackerDBContext(options);
    }

    [Test]
    public void AutoCaptureTime_WhenNoMatchingTemplate_DoesNotModifyCaptureModel()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/firefox",
                WindowTitle = "Google - Mozilla Firefox",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert
        Assert.That(captureModel.ActivityID, Is.Null);
        Assert.That(captureModel.DescriptionID, Is.EqualTo(0));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(0));
    }

    [Test]
    public void AutoCaptureTime_WhenMatchingTemplateExists_SetsActivityDescriptionAndTicket()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        // Create test data
        var activity = new ActivityDatabaseModel
        {
            ActivityID = 1,
            ActivityName = "Development",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 1,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 1,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 1,
            TaskDescription = "Working on feature",
            Hash = "hash1",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 1,
            TicketNumber = "PROJ-123",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 1,
            ApplicationNameLike = "vscode",
            WindowNameLike = "project",
            ActivityID = 1,
            ActivityNavigation = activity,
            DescriptionID = 1,
            DescriptionNavigation = description,
            TicketNumberID = 1,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/vscode",
                WindowTitle = "My Project - Visual Studio Code",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert
        Assert.That(captureModel.ActivityID, Is.EqualTo(1));
        Assert.That(captureModel.DescriptionID, Is.EqualTo(1));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(1));
    }

    [Test]
    public void AutoCaptureTime_CaseInsensitiveMatching_MatchesRegardlessOfCase()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity = new ActivityDatabaseModel
        {
            ActivityID = 2,
            ActivityName = "Testing",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 2,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 2,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 2,
            TaskDescription = "Testing feature",
            Hash = "hash2",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 2,
            TicketNumber = "TEST-456",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 2,
            ApplicationNameLike = "CHROME",
            WindowNameLike = "JIRA",
            ActivityID = 2,
            ActivityNavigation = activity,
            DescriptionID = 2,
            DescriptionNavigation = description,
            TicketNumberID = 2,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/google-chrome",
                WindowTitle = "Jira Dashboard - Google Chrome",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert
        Assert.That(captureModel.ActivityID, Is.EqualTo(2));
        Assert.That(captureModel.DescriptionID, Is.EqualTo(2));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(2));
    }

    [Test]
    public void AutoCaptureTime_WhenApplicationNameDoesNotMatch_DoesNotSetValues()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity = new ActivityDatabaseModel
        {
            ActivityID = 3,
            ActivityName = "Email",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 3,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 3,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 3,
            TaskDescription = "Email work",
            Hash = "hash3",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 3,
            TicketNumber = "EMAIL-789",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 3,
            ApplicationNameLike = "outlook",
            WindowNameLike = "inbox",
            ActivityID = 3,
            ActivityNavigation = activity,
            DescriptionID = 3,
            DescriptionNavigation = description,
            TicketNumberID = 3,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/firefox",
                WindowTitle = "Inbox - Mozilla Firefox",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert
        Assert.That(captureModel.ActivityID, Is.Null);
        Assert.That(captureModel.DescriptionID, Is.EqualTo(0));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(0));
    }

    [Test]
    public void AutoCaptureTime_WhenWindowTitleDoesNotMatch_DoesNotSetValues()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity = new ActivityDatabaseModel
        {
            ActivityID = 4,
            ActivityName = "Coding",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 4,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 4,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 4,
            TaskDescription = "Coding work",
            Hash = "hash4",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 4,
            TicketNumber = "CODE-999",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 4,
            ApplicationNameLike = "vscode",
            WindowNameLike = "backend",
            ActivityID = 4,
            ActivityNavigation = activity,
            DescriptionID = 4,
            DescriptionNavigation = description,
            TicketNumberID = 4,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/vscode",
                WindowTitle = "frontend-project - Visual Studio Code",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert
        Assert.That(captureModel.ActivityID, Is.Null);
        Assert.That(captureModel.DescriptionID, Is.EqualTo(0));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(0));
    }

    [Test]
    public void AutoCaptureTime_WhenEmptyApplicationNameLike_MatchesOnWindowNameOnly()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity = new ActivityDatabaseModel
        {
            ActivityID = 5,
            ActivityName = "Research",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 5,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 5,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 5,
            TaskDescription = "Research work",
            Hash = "hash5",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 5,
            TicketNumber = "RES-111",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 5,
            ApplicationNameLike = "",
            WindowNameLike = "research",
            ActivityID = 5,
            ActivityNavigation = activity,
            DescriptionID = 5,
            DescriptionNavigation = description,
            TicketNumberID = 5,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/firefox",
                WindowTitle = "Research Document - Firefox",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert - Should match because WindowTitle contains "research" (case-insensitive)
        Assert.That(captureModel.ActivityID, Is.EqualTo(5));
        Assert.That(captureModel.DescriptionID, Is.EqualTo(5));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(5));
    }

    [Test]
    public void AutoCaptureTime_WhenEmptyWindowNameLike_MatchesOnApplicationNameOnly()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity = new ActivityDatabaseModel
        {
            ActivityID = 6,
            ActivityName = "Documentation",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 6,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 6,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 6,
            TaskDescription = "Documentation work",
            Hash = "hash6",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 6,
            TicketNumber = "DOC-222",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 6,
            ApplicationNameLike = "word",
            WindowNameLike = "",
            ActivityID = 6,
            ActivityNavigation = activity,
            DescriptionID = 6,
            DescriptionNavigation = description,
            TicketNumberID = 6,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/libreoffice-word",
                WindowTitle = "Document1.docx",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert - Should match because ApplicationPath contains "word" (case-insensitive)
        Assert.That(captureModel.ActivityID, Is.EqualTo(6));
        Assert.That(captureModel.DescriptionID, Is.EqualTo(6));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(6));
    }

    [Test]
    public void AutoCaptureTime_WhenMultipleTemplatesExist_ReturnsFirstMatch()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity1 = new ActivityDatabaseModel
        {
            ActivityID = 7,
            ActivityName = "Activity1",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 7,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 7,
                    ClientName = "Test Client",
                },
            },
        };

        var activity2 = new ActivityDatabaseModel
        {
            ActivityID = 8,
            ActivityName = "Activity2",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 8,
                ProjectName = "Test Project 2",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 8,
                    ClientName = "Test Client 2",
                },
            },
        };

        var description1 = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 7,
            TaskDescription = "Description1",
            Hash = "hash7",
        };

        var description2 = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 8,
            TaskDescription = "Description2",
            Hash = "hash8",
        };

        var ticketNumber1 = new TicketNumberDatabaseModel
        {
            TicketNumberID = 7,
            TicketNumber = "TICK-111",
        };

        var ticketNumber2 = new TicketNumberDatabaseModel
        {
            TicketNumberID = 8,
            TicketNumber = "TICK-222",
        };

        var autoCaptureTemplate1 = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 7,
            ApplicationNameLike = "chrome",
            WindowNameLike = "google",
            ActivityID = 7,
            ActivityNavigation = activity1,
            DescriptionID = 7,
            DescriptionNavigation = description1,
            TicketNumberID = 7,
            TicketNumberNavigation = ticketNumber1,
        };

        var autoCaptureTemplate2 = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 8,
            ApplicationNameLike = "chrome",
            WindowNameLike = "google",
            ActivityID = 8,
            ActivityNavigation = activity2,
            DescriptionID = 8,
            DescriptionNavigation = description2,
            TicketNumberID = 8,
            TicketNumberNavigation = ticketNumber2,
        };

        dbContext.Activity.AddRange(activity1, activity2);
        dbContext.TaskDescription.AddRange(description1, description2);
        dbContext.TicketNumber.AddRange(ticketNumber1, ticketNumber2);
        dbContext.AutoCaptureTemplate.AddRange(autoCaptureTemplate1, autoCaptureTemplate2);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/google-chrome",
                WindowTitle = "Google Search - Chrome",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert - Should match the first template
        Assert.That(captureModel.ActivityID, Is.EqualTo(7));
        Assert.That(captureModel.DescriptionID, Is.EqualTo(7));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(7));
    }

    [Test]
    public void AutoCaptureTime_WhenTemplateApplicationNameLikeIsBlank_MatchesOnWindowTitleOnly()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity = new ActivityDatabaseModel
        {
            ActivityID = 9,
            ActivityName = "Activity9",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 9,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 9,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 9,
            TaskDescription = "Description9",
            Hash = "hash9",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 9,
            TicketNumber = "TICK-999",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 9,
            ApplicationNameLike = "",
            WindowNameLike = "project",
            ActivityID = 9,
            ActivityNavigation = activity,
            DescriptionID = 9,
            DescriptionNavigation = description,
            TicketNumberID = 9,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/vscode",
                WindowTitle = "My Project - Visual Studio Code",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert - Should match because WindowTitle contains "project" (case-insensitive)
        Assert.That(captureModel.ActivityID, Is.EqualTo(9));
        Assert.That(captureModel.DescriptionID, Is.EqualTo(9));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(9));
    }

    [Test]
    public void AutoCaptureTime_WhenTemplateWindowNameLikeIsBlank_MatchesOnApplicationPathOnly()
    {
        // Arrange
        using var dbContext = CreateInMemoryDbContext();

        var activity = new ActivityDatabaseModel
        {
            ActivityID = 10,
            ActivityName = "Activity10",
            ProjectNavigation = new ProjectDatabaseModel
            {
                ProjectID = 10,
                ProjectName = "Test Project",
                ClientNavigation = new ClientDatabaseModel
                {
                    ClientID = 10,
                    ClientName = "Test Client",
                },
            },
        };

        var description = new TaskDescriptionDatabaseModel
        {
            DescriptionID = 10,
            TaskDescription = "Description10",
            Hash = "hash10",
        };

        var ticketNumber = new TicketNumberDatabaseModel
        {
            TicketNumberID = 10,
            TicketNumber = "TICK-1000",
        };

        var autoCaptureTemplate = new AutoCaptureTemplateDatabaseModel
        {
            AutoCaptureTemplateID = 10,
            ApplicationNameLike = "vscode",
            WindowNameLike = "",
            ActivityID = 10,
            ActivityNavigation = activity,
            DescriptionID = 10,
            DescriptionNavigation = description,
            TicketNumberID = 10,
            TicketNumberNavigation = ticketNumber,
        };

        dbContext.Activity.Add(activity);
        dbContext.TaskDescription.Add(description);
        dbContext.TicketNumber.Add(ticketNumber);
        dbContext.AutoCaptureTemplate.Add(autoCaptureTemplate);
        dbContext.SaveChanges();

        var captureModel = new TimeCaptureModel
        {
            WindowInformation = new WindowInformationModel
            {
                ApplicationPath = "/usr/bin/vscode",
                WindowTitle = "My Project - Visual Studio Code",
            },
        };

        // Act
        CaptureHelper.AutoCaptureTime(dbContext, captureModel);

        // Assert - Should match because ApplicationPath contains "vscode" (case-insensitive)
        Assert.That(captureModel.ActivityID, Is.EqualTo(10));
        Assert.That(captureModel.DescriptionID, Is.EqualTo(10));
        Assert.That(captureModel.TicketNumberID, Is.EqualTo(10));
    }
}
