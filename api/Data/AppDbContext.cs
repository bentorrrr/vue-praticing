using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketNote> Notes => Set<TicketNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>()
            .HasMany(t => t.Notes)
            .WithOne()
            .HasForeignKey(n => n.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Ticket>().HasData(
            new Ticket { Id = 1,  Subject = "Login page returns 500 after password reset",     Requester = "diana.perez", Assignee = "anna", Status = TicketStatus.Open,     Priority = TicketPriority.Urgent,  CreatedAt = new DateTime(2024, 1, 10), UpdatedAt = new DateTime(2024, 1, 10) },
            new Ticket { Id = 2,  Subject = "Export CSV hangs on large datasets",              Requester = "marcus.wei",  Assignee = "kit",  Status = TicketStatus.Open,     Priority = TicketPriority.High,    CreatedAt = new DateTime(2024, 1,  9), UpdatedAt = new DateTime(2024, 1,  9) },
            new Ticket { Id = 3,  Subject = "User avatar not updating after upload",           Requester = "sarah.lim",   Assignee = "pom",  Status = TicketStatus.Pending,  Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2024, 1,  8), UpdatedAt = new DateTime(2024, 1,  8) },
            new Ticket { Id = 4,  Subject = "Notification emails going to spam",               Requester = "tom.baker",   Assignee = "anna", Status = TicketStatus.New,      Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2024, 1,  7), UpdatedAt = new DateTime(2024, 1,  7) },
            new Ticket { Id = 5,  Subject = "Dashboard charts blank in Firefox",               Requester = "priya.nair",  Assignee = null,   Status = TicketStatus.New,      Priority = TicketPriority.High,    CreatedAt = new DateTime(2024, 1,  6), UpdatedAt = new DateTime(2024, 1,  6) },
            new Ticket { Id = 6,  Subject = "Billing portal shows wrong currency",             Requester = "james.obi",   Assignee = "kit",  Status = TicketStatus.Open,     Priority = TicketPriority.Urgent,  CreatedAt = new DateTime(2024, 1,  5), UpdatedAt = new DateTime(2024, 1,  5) },
            new Ticket { Id = 7,  Subject = "Search results include archived items",           Requester = "elena.v",     Assignee = "anna", Status = TicketStatus.Resolved, Priority = TicketPriority.Low,     CreatedAt = new DateTime(2024, 1,  4), UpdatedAt = new DateTime(2024, 1,  4) },
            new Ticket { Id = 8,  Subject = "Two-factor auth not sending SMS",                 Requester = "chris.park",  Assignee = "pom",  Status = TicketStatus.Closed,   Priority = TicketPriority.Urgent,  CreatedAt = new DateTime(2024, 1,  3), UpdatedAt = new DateTime(2024, 1,  3) },
            new Ticket { Id = 9,  Subject = "File upload fails over 10MB",                     Requester = "amara.s",     Assignee = null,   Status = TicketStatus.Open,     Priority = TicketPriority.High,    CreatedAt = new DateTime(2024, 1,  2), UpdatedAt = new DateTime(2024, 1,  2) },
            new Ticket { Id = 10, Subject = "Settings page 403 for team admins",               Requester = "lena.h",      Assignee = "anna", Status = TicketStatus.Pending,  Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2024, 1,  1), UpdatedAt = new DateTime(2024, 1,  1) },
            new Ticket { Id = 11, Subject = "Report scheduler duplicating entries",             Requester = "dev.null",    Assignee = "kit",  Status = TicketStatus.Resolved, Priority = TicketPriority.Low,     CreatedAt = new DateTime(2023, 12, 31), UpdatedAt = new DateTime(2023, 12, 31) },
            new Ticket { Id = 12, Subject = "Password strength meter missing",                 Requester = "alex.t",      Assignee = "pom",  Status = TicketStatus.New,      Priority = TicketPriority.Low,     CreatedAt = new DateTime(2023, 12, 30), UpdatedAt = new DateTime(2023, 12, 30) },
            new Ticket { Id = 13, Subject = "Bulk import ignores timezone offset",             Requester = "nina.cross",  Assignee = "anna", Status = TicketStatus.Open,     Priority = TicketPriority.High,    CreatedAt = new DateTime(2023, 12, 29), UpdatedAt = new DateTime(2023, 12, 29) },
            new Ticket { Id = 14, Subject = "Comment thread collapses incorrectly",            Requester = "rob.m",       Assignee = null,   Status = TicketStatus.Pending,  Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2023, 12, 28), UpdatedAt = new DateTime(2023, 12, 28) },
            new Ticket { Id = 15, Subject = "API rate limit response missing Retry-After",     Requester = "dev.smith",   Assignee = "kit",  Status = TicketStatus.Resolved, Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2023, 12, 27), UpdatedAt = new DateTime(2023, 12, 27) },
            new Ticket { Id = 16, Subject = "Dark mode toggle resets on refresh",              Requester = "yuki.t",      Assignee = "anna", Status = TicketStatus.Closed,   Priority = TicketPriority.Low,     CreatedAt = new DateTime(2023, 12, 26), UpdatedAt = new DateTime(2023, 12, 26) },
            new Ticket { Id = 17, Subject = "Webhook delivery order inconsistent",             Requester = "paul.e",      Assignee = "pom",  Status = TicketStatus.Pending,  Priority = TicketPriority.High,    CreatedAt = new DateTime(2023, 12, 25), UpdatedAt = new DateTime(2023, 12, 25) },
            new Ticket { Id = 18, Subject = "Invite email has broken link",                    Requester = "grace.l",     Assignee = "kit",  Status = TicketStatus.Open,     Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2023, 12, 24), UpdatedAt = new DateTime(2023, 12, 24) },
            new Ticket { Id = 19, Subject = "Session timeout too short on mobile",             Requester = "omar.k",      Assignee = null,   Status = TicketStatus.Resolved, Priority = TicketPriority.Urgent,  CreatedAt = new DateTime(2023, 12, 23), UpdatedAt = new DateTime(2023, 12, 23) },
            new Ticket { Id = 20, Subject = "Tag filter not case-insensitive",                 Requester = "mei.c",       Assignee = "anna", Status = TicketStatus.New,      Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2023, 12, 22), UpdatedAt = new DateTime(2023, 12, 22) },
            new Ticket { Id = 21, Subject = "PDF export missing table borders",                Requester = "felix.r",     Assignee = "kit",  Status = TicketStatus.Resolved, Priority = TicketPriority.Low,     CreatedAt = new DateTime(2023, 12, 21), UpdatedAt = new DateTime(2023, 12, 21) },
            new Ticket { Id = 22, Subject = "Account deletion confirmation stuck",             Requester = "ira.b",       Assignee = "pom",  Status = TicketStatus.Resolved, Priority = TicketPriority.High,    CreatedAt = new DateTime(2023, 12, 20), UpdatedAt = new DateTime(2023, 12, 20) },
            new Ticket { Id = 23, Subject = "Keyboard shortcuts overriding browser",           Requester = "sue.d",       Assignee = "anna", Status = TicketStatus.Closed,   Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2023, 12, 19), UpdatedAt = new DateTime(2023, 12, 19) },
            new Ticket { Id = 24, Subject = "Audit log pagination off by one",                 Requester = "henry.p",     Assignee = null,   Status = TicketStatus.Pending,  Priority = TicketPriority.Normal,  CreatedAt = new DateTime(2023, 12, 18), UpdatedAt = new DateTime(2023, 12, 18) }
        );

        modelBuilder.Entity<TicketNote>().HasData(
            new TicketNote { Id = 1,  TicketId = 1,  Author = "anna",    Body = "Checked the logs — NullReferenceException in PasswordResetService.cs:L42.",           CreatedAt = new DateTime(2024, 1, 10,  9,  0, 0) },
            new TicketNote { Id = 2,  TicketId = 1,  Author = "kit",     Body = "Might be related to the token expiry race condition from last sprint.",                CreatedAt = new DateTime(2024, 1, 10, 11, 30, 0) },
            new TicketNote { Id = 3,  TicketId = 1,  Author = "anna",    Body = "Reproduced locally. Pushing a fix today.",                                            CreatedAt = new DateTime(2024, 1, 10, 14,  0, 0) },
            new TicketNote { Id = 4,  TicketId = 2,  Author = "kit",     Body = "Confirmed: the stream isn't chunked, it buffers the whole file in memory.",            CreatedAt = new DateTime(2024, 1,  9, 10,  0, 0) },
            new TicketNote { Id = 5,  TicketId = 2,  Author = "pom",     Body = "Adding streaming export to the roadmap; this is a bigger change.",                    CreatedAt = new DateTime(2024, 1,  9, 15,  0, 0) },
            new TicketNote { Id = 6,  TicketId = 3,  Author = "pom",     Body = "Cache invalidation issue. Will test the fix in staging.",                              CreatedAt = new DateTime(2024, 1,  8, 13,  0, 0) },
            new TicketNote { Id = 7,  TicketId = 5,  Author = "anna",    Body = "Only happens in Firefox 121+. Chrome fine.",                                           CreatedAt = new DateTime(2024, 1,  6,  9,  0, 0) },
            new TicketNote { Id = 8,  TicketId = 5,  Author = "pom",     Body = "Charting library dropped support for Firefox in v4. Need to upgrade.",                 CreatedAt = new DateTime(2024, 1,  6, 10, 30, 0) },
            new TicketNote { Id = 9,  TicketId = 5,  Author = "kit",     Body = "v4.2.1 has a fix for this.",                                                           CreatedAt = new DateTime(2024, 1,  6, 11,  0, 0) },
            new TicketNote { Id = 10, TicketId = 5,  Author = "anna",    Body = "Upgrading. Will need a staging deploy to verify.",                                     CreatedAt = new DateTime(2024, 1,  6, 16,  0, 0) },
            new TicketNote { Id = 11, TicketId = 6,  Author = "kit",     Body = "Locale lookup hits the wrong fallback when billing address is null.",                  CreatedAt = new DateTime(2024, 1,  5, 14,  0, 0) },
            new TicketNote { Id = 12, TicketId = 7,  Author = "anna",    Body = "Archive flag not excluded from the search index query.",                                CreatedAt = new DateTime(2024, 1,  4, 10,  0, 0) },
            new TicketNote { Id = 13, TicketId = 7,  Author = "anna",    Body = "Fixed in PR #217. Deployed.",                                                          CreatedAt = new DateTime(2024, 1,  4, 17,  0, 0) },
            new TicketNote { Id = 14, TicketId = 9,  Author = "pom",     Body = "Nginx has a 10MB client_max_body_size limit. Adjusted to 50MB.",                       CreatedAt = new DateTime(2024, 1,  2,  9,  0, 0) },
            new TicketNote { Id = 15, TicketId = 9,  Author = "kit",     Body = "Also need to increase the S3 multipart threshold.",                                    CreatedAt = new DateTime(2024, 1,  2, 11,  0, 0) },
            new TicketNote { Id = 16, TicketId = 9,  Author = "anna",    Body = "Both done. Needs QA sign-off before closing.",                                         CreatedAt = new DateTime(2024, 1,  2, 15,  0, 0) },
            new TicketNote { Id = 17, TicketId = 10, Author = "anna",    Body = "IAM policy for team_admin role is missing the /settings read permission.",              CreatedAt = new DateTime(2024, 1,  1, 10,  0, 0) },
            new TicketNote { Id = 18, TicketId = 11, Author = "kit",     Body = "Race condition in the scheduler lock acquisition.",                                     CreatedAt = new DateTime(2023, 12, 31,  9,  0, 0) },
            new TicketNote { Id = 19, TicketId = 11, Author = "kit",     Body = "Fixed with a distributed lock. Closed.",                                               CreatedAt = new DateTime(2023, 12, 31, 16,  0, 0) },
            new TicketNote { Id = 20, TicketId = 13, Author = "anna",    Body = "The importer converts to UTC before applying the tz offset instead of after.",          CreatedAt = new DateTime(2023, 12, 29,  9,  0, 0) },
            new TicketNote { Id = 21, TicketId = 13, Author = "pom",     Body = "Affects about 12% of imports in the last 30 days.",                                    CreatedAt = new DateTime(2023, 12, 29, 11,  0, 0) },
            new TicketNote { Id = 22, TicketId = 13, Author = "kit",     Body = "PR up for review.",                                                                    CreatedAt = new DateTime(2023, 12, 29, 14,  0, 0) },
            new TicketNote { Id = 23, TicketId = 13, Author = "anna",    Body = "Review done. Merge tomorrow after QA.",                                                CreatedAt = new DateTime(2023, 12, 29, 17,  0, 0) },
            new TicketNote { Id = 24, TicketId = 14, Author = "pom",     Body = "Thread depth calculation is off by one when the root comment is deleted.",              CreatedAt = new DateTime(2023, 12, 28, 13,  0, 0) },
            new TicketNote { Id = 25, TicketId = 16, Author = "anna",    Body = "Toggling dark mode writes to localStorage but the SSR page reads a cookie.",           CreatedAt = new DateTime(2023, 12, 26, 10,  0, 0) },
            new TicketNote { Id = 26, TicketId = 16, Author = "anna",    Body = "Fixed. Migrated to cookie-based theme persistence.",                                   CreatedAt = new DateTime(2023, 12, 26, 15,  0, 0) },
            new TicketNote { Id = 27, TicketId = 17, Author = "pom",     Body = "Queue consumer doesn't guarantee FIFO. Needs message ordering.",                        CreatedAt = new DateTime(2023, 12, 25, 10,  0, 0) },
            new TicketNote { Id = 28, TicketId = 18, Author = "kit",     Body = "The invite URL builder uses HTTP in production — link fails.",                          CreatedAt = new DateTime(2023, 12, 24,  9,  0, 0) },
            new TicketNote { Id = 29, TicketId = 18, Author = "grace.l", Body = "I clicked it three times and gave up.",                                                CreatedAt = new DateTime(2023, 12, 24, 10,  0, 0) },
            new TicketNote { Id = 30, TicketId = 18, Author = "kit",     Body = "Fixed scheme detection. Deploy in next release.",                                       CreatedAt = new DateTime(2023, 12, 24, 14,  0, 0) },
            new TicketNote { Id = 31, TicketId = 20, Author = "anna",    Body = "The tag filter uses = instead of ILIKE.",                                               CreatedAt = new DateTime(2023, 12, 22, 10,  0, 0) },
            new TicketNote { Id = 32, TicketId = 20, Author = "kit",     Body = "Should use LOWER() on both sides or switch to ILIKE.",                                 CreatedAt = new DateTime(2023, 12, 22, 14,  0, 0) },
            new TicketNote { Id = 33, TicketId = 21, Author = "kit",     Body = "jsPDF doesn't include borders by default. Need to pass borderStyle.",                  CreatedAt = new DateTime(2023, 12, 21, 11,  0, 0) },
            new TicketNote { Id = 34, TicketId = 23, Author = "anna",    Body = "Ctrl+F and Ctrl+S are captured by our shortcut handler before the browser sees them.",  CreatedAt = new DateTime(2023, 12, 19,  9,  0, 0) },
            new TicketNote { Id = 35, TicketId = 23, Author = "pom",     Body = "We need to check event.target — skip if it's an input/textarea.",                      CreatedAt = new DateTime(2023, 12, 19, 11,  0, 0) },
            new TicketNote { Id = 36, TicketId = 23, Author = "anna",    Body = "PR merged. Testing in staging.",                                                       CreatedAt = new DateTime(2023, 12, 19, 15,  0, 0) },
            new TicketNote { Id = 37, TicketId = 24, Author = "henry.p", Body = "The total count is right but the page slice is offset by 1 at page boundaries.",       CreatedAt = new DateTime(2023, 12, 18, 10,  0, 0) }
        );
    }
}
