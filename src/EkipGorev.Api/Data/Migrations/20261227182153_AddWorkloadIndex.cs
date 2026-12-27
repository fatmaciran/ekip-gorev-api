using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EkipGorev.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkloadIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tasks_AssigneeId",
                table: "Tasks");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Workload",
                table: "Tasks",
                columns: new[] { "AssigneeId", "Status", "DueDate", "StartedAt", "CompletedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tasks_Workload",
                table: "Tasks");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssigneeId",
                table: "Tasks",
                column: "AssigneeId");
        }
    }
}
