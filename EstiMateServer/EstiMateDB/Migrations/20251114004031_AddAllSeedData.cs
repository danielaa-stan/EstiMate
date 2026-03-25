using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EstiMateDB.Migrations
{
    /// <inheritdoc />
    public partial class AddAllSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Buyer" },
                    { 3, "Contractor" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FullName", "PasswordHash", "RoleId" },
                values: new object[,]
                {
                    { 1, "admin@platform.com", "System Admin", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 1 },
                    { 2, "moderator@platform.com", "Maria Stepanenko", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 1 },
                    { 3, "buyer1@platform.com", "Anna Novak", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 2 },
                    { 4, "buyer2@platform.com", "Petro Kovalenko", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 2 },
                    { 5, "buyer3@platform.com", "Sophia Melnyk", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 2 },
                    { 6, "contractor1@platform.com", "Ivan Hnatiuk", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 3 },
                    { 7, "contractor2@platform.com", "Olga Koval", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 3 },
                    { 8, "contractor3@platform.com", "Dmytro Shevchenko", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 3 },
                    { 9, "contractor4@platform.com", "Natalia Bondar", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 3 },
                    { 10, "contractor5@platform.com", "Andriy Tkachenko", "AQAAAAEAACcQAAAAEN3et3et3et3et3et", 3 }
                });

            migrationBuilder.InsertData(
                table: "AdminActions",
                columns: new[] { "Id", "ActionType", "AdminUserId", "Reason", "TargetUserId", "Timestamp" },
                values: new object[,]
                {
                    { 1, "Warning", 1, "Missed deadline by 2 days on previous project", 6, new DateTime(2025, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "System Update", 2, "Updated platform terms and conditions", null, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Account Verification", 1, "Verified contractor credentials and portfolio", 8, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Dispute Resolution", 2, "Resolved payment dispute for cancelled project", 4, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "BuyerId", "Description", "EstimatedDeadline", "InitialBudget", "PostDate", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 3, "Need a cross-platform application for Android/iOS with order management, payment integration, and real-time notifications.", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000.00m, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "In Progress", "Mobile App for Placing Orders" },
                    { 2, 4, "Full-featured e-commerce platform with inventory management, shopping cart, payment gateway, and admin dashboard.", new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 8000.00m, new DateTime(2025, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "E-commerce Website Development" },
                    { 3, 5, "Modernize existing corporate website with new design, improved UX, and CMS integration.", new DateTime(2026, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 3500.00m, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Corporate Website Redesign" },
                    { 4, 3, "Single page website with animations, contact form, and analytics integration.", new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 1500.00m, new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", "Landing Page for Marketing Campaign" },
                    { 5, 4, "Custom system for tracking inventory, suppliers, and orders.", new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 6000.00m, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cancelled", "Inventory Management System" }
                });

            migrationBuilder.InsertData(
                table: "Teams",
                columns: new[] { "Id", "LeaderUserId", "Name" },
                values: new object[,]
                {
                    { 1, 7, "Web Masters Team" },
                    { 2, 8, "Mobile Dev Squad" },
                    { 3, 9, "Full Stack Experts" }
                });

            migrationBuilder.InsertData(
                table: "Bids",
                columns: new[] { "Id", "ContractorId", "DeliveryDays", "IsAccepted", "Message", "Price", "ProjectId", "ProposedDeadline", "SubmittedAt" },
                values: new object[,]
                {
                    { 1, 6, 75, true, "Ready to start immediately. Have 5+ years experience with Flutter and React Native. Portfolio available.", 4800.00m, 1, new DateTime(2026, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 8, 60, false, "Mobile app specialist with team support. Can deliver faster with premium quality.", 5200.00m, 1, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 7, 90, false, "Experienced team with proven e-commerce projects. Can provide references and previous work samples.", 7500.00m, 2, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 9, 85, false, "Full-stack team specializing in e-commerce. Includes SEO optimization and marketing tools integration.", 7800.00m, 2, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 10, 95, false, "Budget-friendly solution without compromising quality. Using proven frameworks and best practices.", 7200.00m, 2, new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 6, 60, false, "Specialized in corporate website design with modern UI/UX trends. WordPress CMS integration included.", 3200.00m, 3, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 8, 55, false, "Fast turnaround with dedicated team. Can start within 3 days of acceptance.", 3400.00m, 3, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 10, 30, true, "Landing page expert with conversion optimization focus. Includes responsive design and animations.", 1400.00m, 4, new DateTime(2025, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "TeamMembers",
                columns: new[] { "Id", "RoleInTeam", "TeamId", "UserId" },
                values: new object[,]
                {
                    { 1, "Team Lead", 1, 7 },
                    { 2, "Frontend Developer", 1, 6 },
                    { 3, "Backend Developer", 1, 10 },
                    { 4, "Team Lead", 2, 8 },
                    { 5, "iOS Developer", 2, 9 },
                    { 6, "Team Lead", 3, 9 },
                    { 7, "Full Stack Developer", 3, 6 }
                });

            migrationBuilder.InsertData(
                table: "Contracts",
                columns: new[] { "Id", "BidId", "ContractorId", "FinalDeadline", "FinalPrice", "FinishedAt", "ProjectId", "StartedAt", "Status" },
                values: new object[,]
                {
                    { 1, 1, 6, new DateTime(2026, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 4800.00m, null, 1, new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active" },
                    { 2, 8, 10, new DateTime(2025, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1400.00m, new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed" }
                });

            migrationBuilder.InsertData(
                table: "ProjectStages",
                columns: new[] { "Id", "CompletionDate", "ContractId", "Description", "EstimatedDate", "Price", "ProjectId", "Status", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, new DateTime(2025, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1000.00m, null, "Completed", "Design and UX/UI" },
                    { 2, null, 1, null, new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2000.00m, null, "In Progress", "Backend API Development" },
                    { 3, null, 1, null, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1200.00m, null, "Pending", "Frontend Development" },
                    { 4, null, 1, null, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 400.00m, null, "Pending", "Testing and Quality Assurance" },
                    { 5, null, 1, null, new DateTime(2026, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 200.00m, null, "Pending", "Deployment and Release" },
                    { 6, new DateTime(2025, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, new DateTime(2025, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 400.00m, null, "Completed", "Design Mockups" },
                    { 7, new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 700.00m, null, "Completed", "Development and Integration" },
                    { 8, new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 300.00m, null, "Completed", "Testing and Launch" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminActions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AdminActions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AdminActions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AdminActions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ProjectStages",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Teams",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
