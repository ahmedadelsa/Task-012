using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedCare_Project_Lec012.Migrations
{
    /// <inheritdoc />
    public partial class addPatientData : Migration
    {
        /// <inheritdoc />ا
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (101, 'Lina Hassan', 'Flu', '2025-09-29 08:00:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (102, 'Omar Khaled', 'Diabetes', '2025-09-29 08:30:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (103, 'Sara Youssef', 'Asthma', '2025-09-29 09:00:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (104, 'Tamer Adel', 'Back Pain', '2025-09-29 09:30:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (105, 'Mona Fathy', 'Migraine', '2025-09-29 10:00:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (106, 'Ahmed Samir', 'Hypertension', '2025-09-29 10:30:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (107, 'Nour Salah', 'Allergy', '2025-09-29 11:00:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (108, 'Khaled Mahmoud', 'Arthritis', '2025-09-29 11:30:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (109, 'Rania Fawzy', 'Flu', '2025-09-29 12:00:00')");
            migrationBuilder.Sql("INSERT INTO Patients (Id, Name, Disease, CheckTime) VALUES (110, 'Youssef Hany', 'Diabetes', '2025-09-29 12:30:00')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE patients");
        }
    }
}
