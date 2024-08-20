using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WordCraft.Data.Migrations
{
    /// <inheritdoc />
    public partial class Added_PlanId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "PlanId",
                table: "Users",
                type: "smallint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "Users");
        }
    }
}
