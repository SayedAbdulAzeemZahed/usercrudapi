using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserCrudApi.Migrations
{
    /// <inheritdoc />
    public partial class AddingEmployeeRoleMappingAndRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeRoleMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeRoleMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeRoleMapping_Employee",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeRoleMapping_Role",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeRoleMappings_RoleId",
                table: "EmployeeRoleMappings",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UK_EmployeeRoleMapping",
                table: "EmployeeRoleMappings",
                columns: new[] { "EmployeeId", "RoleId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeRoleMappings");
        }
    }
}
