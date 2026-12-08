using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaWebsite.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMacedonianContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DescriptionMk",
                table: "Services",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameMk",
                table: "Services",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentMk",
                table: "News",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SummaryMk",
                table: "News",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleMk",
                table: "News",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionMk",
                table: "Movies",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescriptionMk",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "NameMk",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ContentMk",
                table: "News");

            migrationBuilder.DropColumn(
                name: "SummaryMk",
                table: "News");

            migrationBuilder.DropColumn(
                name: "TitleMk",
                table: "News");

            migrationBuilder.DropColumn(
                name: "DescriptionMk",
                table: "Movies");
        }
    }
}
