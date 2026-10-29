using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroupFlow.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseSessionOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerUserId",
                table: "CourseSessions",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "CourseSessions");
        }
    }
}
