using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace ServiceDesk.Api.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Subject = table.Column<string>(type: "TEXT", nullable: false),
                    Requester = table.Column<string>(type: "TEXT", nullable: false),
                    Assignee = table.Column<string>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TicketNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TicketId = table.Column<int>(type: "INTEGER", nullable: false),
                    Author = table.Column<string>(type: "TEXT", nullable: false),
                    Body = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TicketNotes_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "Assignee", "CreatedAt", "Priority", "Requester", "Status", "Subject", "UpdatedAt" },
                values: new object[,]
                {
                    { 1,  "anna", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "diana.perez", 1, "Login page returns 500 after password reset",     new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2,  "kit",  new DateTime(2024, 1,  9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "marcus.wei",  1, "Export CSV hangs on large datasets",              new DateTime(2024, 1,  9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3,  "pom",  new DateTime(2024, 1,  8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "sarah.lim",   2, "User avatar not updating after upload",           new DateTime(2024, 1,  8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4,  "anna", new DateTime(2024, 1,  7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "tom.baker",   0, "Notification emails going to spam",               new DateTime(2024, 1,  7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5,  null,   new DateTime(2024, 1,  6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "priya.nair",  0, "Dashboard charts blank in Firefox",               new DateTime(2024, 1,  6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6,  "kit",  new DateTime(2024, 1,  5, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "james.obi",   1, "Billing portal shows wrong currency",             new DateTime(2024, 1,  5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7,  "anna", new DateTime(2024, 1,  4, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "elena.v",     3, "Search results include archived items",           new DateTime(2024, 1,  4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8,  "pom",  new DateTime(2024, 1,  3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "chris.park",  4, "Two-factor auth not sending SMS",                 new DateTime(2024, 1,  3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9,  null,   new DateTime(2024, 1,  2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "amara.s",     1, "File upload fails over 10MB",                     new DateTime(2024, 1,  2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "anna", new DateTime(2024, 1,  1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "lena.h",      2, "Settings page 403 for team admins",               new DateTime(2024, 1,  1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "kit",  new DateTime(2023, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "dev.null",   3, "Report scheduler duplicating entries",             new DateTime(2023, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "pom",  new DateTime(2023, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "alex.t",     0, "Password strength meter missing",                 new DateTime(2023, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "anna", new DateTime(2023, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "nina.cross",  1, "Bulk import ignores timezone offset",             new DateTime(2023, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, null,   new DateTime(2023, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "rob.m",       2, "Comment thread collapses incorrectly",           new DateTime(2023, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "kit",  new DateTime(2023, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "dev.smith",   3, "API rate limit response missing Retry-After",     new DateTime(2023, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "anna", new DateTime(2023, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "yuki.t",      4, "Dark mode toggle resets on refresh",              new DateTime(2023, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "pom",  new DateTime(2023, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "paul.e",      2, "Webhook delivery order inconsistent",             new DateTime(2023, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, "kit",  new DateTime(2023, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "grace.l",     1, "Invite email has broken link",                    new DateTime(2023, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, null,   new DateTime(2023, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "omar.k",      3, "Session timeout too short on mobile",             new DateTime(2023, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, "anna", new DateTime(2023, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "mei.c",       0, "Tag filter not case-insensitive",                 new DateTime(2023, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, "kit",  new DateTime(2023, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "felix.r",     3, "PDF export missing table borders",                new DateTime(2023, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, "pom",  new DateTime(2023, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "ira.b",       3, "Account deletion confirmation stuck",             new DateTime(2023, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, "anna", new DateTime(2023, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "sue.d",       4, "Keyboard shortcuts overriding browser",           new DateTime(2023, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, null,   new DateTime(2023, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "henry.p",     2, "Audit log pagination off by one",                 new DateTime(2023, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "TicketNotes",
                columns: new[] { "Id", "Author", "Body", "CreatedAt", "TicketId" },
                values: new object[,]
                {
                    { 1,  "anna",    "Checked the logs — NullReferenceException in PasswordResetService.cs:L42.",          new DateTime(2024, 1, 10,  9,  0, 0, 0, DateTimeKind.Unspecified), 1  },
                    { 2,  "kit",     "Might be related to the token expiry race condition from last sprint.",               new DateTime(2024, 1, 10, 11, 30, 0, 0, DateTimeKind.Unspecified), 1  },
                    { 3,  "anna",    "Reproduced locally. Pushing a fix today.",                                           new DateTime(2024, 1, 10, 14,  0, 0, 0, DateTimeKind.Unspecified), 1  },
                    { 4,  "kit",     "Confirmed: the stream isn't chunked, it buffers the whole file in memory.",          new DateTime(2024, 1,  9, 10,  0, 0, 0, DateTimeKind.Unspecified), 2  },
                    { 5,  "pom",     "Adding streaming export to the roadmap; this is a bigger change.",                   new DateTime(2024, 1,  9, 15,  0, 0, 0, DateTimeKind.Unspecified), 2  },
                    { 6,  "pom",     "Cache invalidation issue. Will test the fix in staging.",                             new DateTime(2024, 1,  8, 13,  0, 0, 0, DateTimeKind.Unspecified), 3  },
                    { 7,  "anna",    "Only happens in Firefox 121+. Chrome fine.",                                          new DateTime(2024, 1,  6,  9,  0, 0, 0, DateTimeKind.Unspecified), 5  },
                    { 8,  "pom",     "Charting library dropped support for Firefox in v4. Need to upgrade.",                new DateTime(2024, 1,  6, 10, 30, 0, 0, DateTimeKind.Unspecified), 5  },
                    { 9,  "kit",     "v4.2.1 has a fix for this.",                                                         new DateTime(2024, 1,  6, 11,  0, 0, 0, DateTimeKind.Unspecified), 5  },
                    { 10, "anna",    "Upgrading. Will need a staging deploy to verify.",                                    new DateTime(2024, 1,  6, 16,  0, 0, 0, DateTimeKind.Unspecified), 5  },
                    { 11, "kit",     "Locale lookup hits the wrong fallback when billing address is null.",                 new DateTime(2024, 1,  5, 14,  0, 0, 0, DateTimeKind.Unspecified), 6  },
                    { 12, "anna",    "Archive flag not excluded from the search index query.",                               new DateTime(2024, 1,  4, 10,  0, 0, 0, DateTimeKind.Unspecified), 7  },
                    { 13, "anna",    "Fixed in PR #217. Deployed.",                                                         new DateTime(2024, 1,  4, 17,  0, 0, 0, DateTimeKind.Unspecified), 7  },
                    { 14, "pom",     "Nginx has a 10MB client_max_body_size limit. Adjusted to 50MB.",                      new DateTime(2024, 1,  2,  9,  0, 0, 0, DateTimeKind.Unspecified), 9  },
                    { 15, "kit",     "Also need to increase the S3 multipart threshold.",                                   new DateTime(2024, 1,  2, 11,  0, 0, 0, DateTimeKind.Unspecified), 9  },
                    { 16, "anna",    "Both done. Needs QA sign-off before closing.",                                        new DateTime(2024, 1,  2, 15,  0, 0, 0, DateTimeKind.Unspecified), 9  },
                    { 17, "anna",    "IAM policy for team_admin role is missing the /settings read permission.",             new DateTime(2024, 1,  1, 10,  0, 0, 0, DateTimeKind.Unspecified), 10 },
                    { 18, "kit",     "Race condition in the scheduler lock acquisition.",                                    new DateTime(2023, 12, 31,  9,  0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 19, "kit",     "Fixed with a distributed lock. Closed.",                                              new DateTime(2023, 12, 31, 16,  0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 20, "anna",    "The importer converts to UTC before applying the tz offset instead of after.",         new DateTime(2023, 12, 29,  9,  0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 21, "pom",     "Affects about 12% of imports in the last 30 days.",                                   new DateTime(2023, 12, 29, 11,  0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 22, "kit",     "PR up for review.",                                                                   new DateTime(2023, 12, 29, 14,  0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 23, "anna",    "Review done. Merge tomorrow after QA.",                                               new DateTime(2023, 12, 29, 17,  0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 24, "pom",     "Thread depth calculation is off by one when the root comment is deleted.",             new DateTime(2023, 12, 28, 13,  0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 25, "anna",    "Toggling dark mode writes to localStorage but the SSR page reads a cookie.",          new DateTime(2023, 12, 26, 10,  0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 26, "anna",    "Fixed. Migrated to cookie-based theme persistence.",                                  new DateTime(2023, 12, 26, 15,  0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 27, "pom",     "Queue consumer doesn't guarantee FIFO. Needs message ordering.",                       new DateTime(2023, 12, 25, 10,  0, 0, 0, DateTimeKind.Unspecified), 17 },
                    { 28, "kit",     "The invite URL builder uses HTTP in production — link fails.",                         new DateTime(2023, 12, 24,  9,  0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 29, "grace.l", "I clicked it three times and gave up.",                                               new DateTime(2023, 12, 24, 10,  0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 30, "kit",     "Fixed scheme detection. Deploy in next release.",                                      new DateTime(2023, 12, 24, 14,  0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 31, "anna",    "The tag filter uses = instead of ILIKE.",                                              new DateTime(2023, 12, 22, 10,  0, 0, 0, DateTimeKind.Unspecified), 20 },
                    { 32, "kit",     "Should use LOWER() on both sides or switch to ILIKE.",                                new DateTime(2023, 12, 22, 14,  0, 0, 0, DateTimeKind.Unspecified), 20 },
                    { 33, "kit",     "jsPDF doesn't include borders by default. Need to pass borderStyle.",                 new DateTime(2023, 12, 21, 11,  0, 0, 0, DateTimeKind.Unspecified), 21 },
                    { 34, "anna",    "Ctrl+F and Ctrl+S are captured by our shortcut handler before the browser sees them.", new DateTime(2023, 12, 19,  9,  0, 0, 0, DateTimeKind.Unspecified), 23 },
                    { 35, "pom",     "We need to check event.target — skip if it's an input/textarea.",                    new DateTime(2023, 12, 19, 11,  0, 0, 0, DateTimeKind.Unspecified), 23 },
                    { 36, "anna",    "PR merged. Testing in staging.",                                                      new DateTime(2023, 12, 19, 15,  0, 0, 0, DateTimeKind.Unspecified), 23 },
                    { 37, "henry.p", "The total count is right but the page slice is offset by 1 at page boundaries.",      new DateTime(2023, 12, 18, 10,  0, 0, 0, DateTimeKind.Unspecified), 24 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TicketNotes_TicketId",
                table: "TicketNotes",
                column: "TicketId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "TicketNotes");
            migrationBuilder.DropTable(name: "Tickets");
        }
    }
}
