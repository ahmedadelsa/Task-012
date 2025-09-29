using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedCare_Project_Lec012.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDoctorModel2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Doctors (Id, Name, WorkTime, PatientId, SpecializationId) VALUES(1, 'Dr. Ahmed Ali', '2025-09-29 09:00:00', 101, 1),(2, 'Dr. Sara Mohamed', '2025-09-29 10:00:00', 102, 2),(3, 'Dr. Omar Hassan', '2025-09-29 11:00:00', 103, 3),(4, 'Dr. Mona Fathy', '2025-09-29 12:00:00', 104, 4),(5, 'Dr. Khaled Samir', '2025-09-29 13:00:00', 105, 5),(6, 'Dr. Laila Mahmoud', '2025-09-29 14:00:00', 106, 6),(7, 'Dr. Ahmed Fathy', '2025-09-29 15:00:00', 107, 7),(8, 'Dr. Nour Salah', '2025-09-29 16:00:00', 108, 8),(9, 'Dr. Tamer Mostafa', '2025-09-29 17:00:00', 109, 9),(10, 'Dr. Rania Adel', '2025-09-29 18:00:00', 110, 10);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE doctors");
        }
    }
}
