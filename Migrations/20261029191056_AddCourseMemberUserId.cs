using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroupFlow.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseMemberUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "CourseMembers",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CourseMembers");
        }
    }
}
