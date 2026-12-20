using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "CreatedAt", "DateOfBirth", "Email", "Gender", "JoinDate", "Name", "Phone", "Photo", "UpdatedAt", "Address_BuildingNumber", "Address_City", "Address_Street" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1998, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.adel@mail.com", 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Omar Adel", "01098765432", null, null, 12, "Cairo", "Tahrir Street" },
                    { 2, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2000, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "nour.samy@mail.com", 2, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nour Samy", "01198765432", null, null, 8, "Giza", "Nile Street" },
                    { 3, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2000, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed@example.com", 1, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ahmed Mohamed", "01012345678", null, null, 25, "Cairo", "Nasr City" }
                });
            migrationBuilder.InsertData(
                table: "Plans",
                columns: new[] { "Id", "Description", "DurationDays", "IsActive", "Name", "PlanType", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Full gym floor access during staffed hours.", 30, true, "Basic Monthly", 1, 700m, null },
                    { 2, "Gym floor + group classes, one free PT session.", 90, true, "Standard Quarterly", 2, 1800m, null },
                    { 3, "Unlimited classes, locker and a monthly body scan.", 180, true, "Premium Half-Year", 3, 3200m, null },
                    { 4, "Everything included, 4 PT sessions and guest passes.", 365, true, "Annual Elite", 4, 5500m, null },
                    { 5, "Off-peak access for students with a valid ID.", 30, false, "Student Monthly", 1, 450m, null }
                });
            migrationBuilder.InsertData(
                table: "Trainers",
                columns: new[] { "Id", "DateOfBirth", "Email", "Gender", "HireDate", "Name", "Phone", "Speciality", "Address_BuildingNumber", "Address_City", "Address_Street" },
                values: new object[,]
                {
                    { 1, new DateTime(1990, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.samy@gym.com", 1, new DateTime(2020, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ahmed Samy", "01012345678", 0, 12, "Cairo", "Tahrir Street" },
                    { 2, new DateTime(1995, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "sara.adel@gym.com", 2, new DateTime(2021, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sara Adel", "01123456789", 1, 5, "Giza", "Nile Street" },
                    { 3, new DateTime(1988, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.khaled@gym.com", 1, new DateTime(2019, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Omar Khaled", "01234567890", 3, 20, "Alexandria", "Corniche Road" }
                });
            migrationBuilder.InsertData(
                table: "MemberPlans",
                columns: new[] { "Id", "EndDate", "MemberId", "PlanId", "StartDate" },
                values: new object[] { 1, new DateTime(2027, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "MemberPlans", keyColumn: "Id", keyValues: new object[] { 1 });
            migrationBuilder.DeleteData(table: "Members", keyColumn: "Id", keyValues: new object[] { 1, 2, 3 });
            migrationBuilder.DeleteData(table: "Plans", keyColumn: "Id", keyValues: new object[] { 1, 2, 3, 4, 5 });
            migrationBuilder.DeleteData(table: "Trainers", keyColumn: "Id", keyValues: new object[] { 1, 2, 3 });
        }
    }
}
