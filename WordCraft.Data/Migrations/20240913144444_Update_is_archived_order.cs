using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WordCraft.Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_is_archived_order : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add column for manual archiving
            migrationBuilder.AddColumn<bool>(
                name: "IsManuallyArchived",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);
            
            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION calculate_is_archived(order_date TIMESTAMPTZ, manually_archived BOOLEAN)
                RETURNS BOOLEAN AS $$
                BEGIN
                    RETURN manually_archived OR (CURRENT_TIMESTAMP - order_date) > interval '15 minutes';
                END;
                $$ LANGUAGE plpgsql immutable;
            ");

            // Modify IsArchived column to use the function with both parameters
            migrationBuilder.AlterColumn<bool>(
                name: "IsArchived",
                table: "Orders",
                type: "boolean",
                nullable: false,
                computedColumnSql: "calculate_is_archived(\"OrderDate\", \"IsManuallyArchived\")",
                stored: true,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsManuallyArchived",
                table: "Orders");

            migrationBuilder.AlterColumn<bool>(
                name: "IsArchived",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComputedColumnSql: "calculate_is_archived(\"OrderDate\")");
        }
    }
}
