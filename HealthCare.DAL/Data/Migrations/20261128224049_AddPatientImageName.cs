using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthCare.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientImageName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Patients",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Patients");
        }
    }
}
