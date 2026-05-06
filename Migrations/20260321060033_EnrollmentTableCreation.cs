using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollegeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class EnrollmentTableCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ModuleInstructors",
                columns: table => new
                {
                    ModuleCode = table.Column<int>(type: "integer", nullable: false),
                    InstructorCode = table.Column<int>(type: "integer", nullable: false),
                    ModuleCode1 = table.Column<int>(type: "integer", nullable: false),
                    InstructorCode1 = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleInstructors", x => new { x.ModuleCode, x.InstructorCode });
                    table.ForeignKey(
                        name: "FK_ModuleInstructors_Instructors_InstructorCode1",
                        column: x => x.InstructorCode1,
                        principalTable: "Instructors",
                        principalColumn: "InstructorCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ModuleInstructors_Modules_ModuleCode1",
                        column: x => x.ModuleCode1,
                        principalTable: "Modules",
                        principalColumn: "ModuleCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModuleInstructors_InstructorCode1",
                table: "ModuleInstructors",
                column: "InstructorCode1");

            migrationBuilder.CreateIndex(
                name: "IX_ModuleInstructors_ModuleCode1",
                table: "ModuleInstructors",
                column: "ModuleCode1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModuleInstructors");
        }
    }
}
