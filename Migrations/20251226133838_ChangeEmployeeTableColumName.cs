using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserCrudApi.Migrations
{
    /// <inheritdoc />
    public partial class ChangeEmployeeTableColumName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeType",
                table: "Employees",
                newName: "EmployeeTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeTypeId",
                table: "Employees",
                newName: "EmployeeType");
        }
    }
}
