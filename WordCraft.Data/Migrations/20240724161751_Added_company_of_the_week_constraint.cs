using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WordCraft.Data.Migrations
{
    /// <inheritdoc />
    public partial class Added_company_of_the_week_constraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompanyWorkTimes_CompanyId",
                table: "CompanyWorkTimes");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyWorkTimes_CompanyId_DayOfTheWeek",
                table: "CompanyWorkTimes",
                columns: new[] { "CompanyId", "DayOfTheWeek" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompanyWorkTimes_CompanyId_DayOfTheWeek",
                table: "CompanyWorkTimes");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyWorkTimes_CompanyId",
                table: "CompanyWorkTimes",
                column: "CompanyId");
        }
    }
}
