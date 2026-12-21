using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_MVC_Route_Project.Migrations
{
    /// <inheritdoc />
    public partial class FixEmailCheckConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "Trainer_Email_FormatCheck",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "Member_Email_FormatCheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "Trainer_Email_FormatCheck",
                table: "Trainers",
                sql: "Email like '%_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "Member_Email_FormatCheck",
                table: "Members",
                sql: "Email like '%_@_%._%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "Trainer_Email_FormatCheck",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "Member_Email_FormatCheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "Trainer_Email_FormatCheck",
                table: "Trainers",
                sql: "Email like '_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "Member_Email_FormatCheck",
                table: "Members",
                sql: "Email like '_@_%._%'");
        }
    }
}
