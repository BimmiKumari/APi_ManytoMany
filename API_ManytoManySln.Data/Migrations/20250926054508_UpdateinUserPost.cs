using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_ManytoMany.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateinUserPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isAuthor",
                table: "UserPosts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isAuthor",
                table: "UserPosts");
        }
    }
}
