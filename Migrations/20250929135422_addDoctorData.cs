using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedCare_Project_Lec012.Migrations
{
    /// <inheritdoc />
    public partial class addDoctorData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (1, 'Gamaliel Keerl', '2025-09-29T00:00:00Z', 'Nuclear Power Engineer', 1, 'Marys Grgic');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (2, 'Cameron Darcy', '2025-09-29T00:00:00Z', 'Software Engineer III', 2, 'Shirley Fuente');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (3, 'Freida Amys', '2025-09-29T00:00:00Z', 'Media Manager III', 3, 'Sheffie Blazek');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (4, 'Tom Enderby', '2025-09-29T00:00:00Z', 'Web Designer III', 4, 'Arnie Bousler');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (5, 'Elita Vye', '2025-09-29T00:00:00Z', 'VP Marketing', 5, 'Winni Handasyde');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (6, 'Brendan Cartwright', '2025-09-29T00:00:00Z', 'Senior Cost Accountant', 6, 'Nathanael Petrelli');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (7, 'Adriane Hammor', '2025-09-29T00:00:00Z', 'Staff Scientist', 7, 'Heida Girkins');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (8, 'Pace Launchbury', '2025-09-29T00:00:00Z', 'Design Engineer', 8, 'Dodie Yven');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (9, 'Corbie Rapinett', '2025-09-29T00:00:00Z', 'Sales Representative', 9, 'Saunders Dalgliesh');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (10, 'Gusta Ibbetson', '2025-09-29T00:00:00Z', 'Senior Quality Engineer', 10, 'Rebeka Blades');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (11, 'Chrissie Boome', '2025-09-29T00:00:00Z', 'Web Developer IV', 11, 'Laural Bowes');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (12, 'Theo Wickson', '2025-09-29T00:00:00Z', 'Administrative Officer', 12, 'Joletta Hortop');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (13, 'Fawn Raubheim', '2025-09-29T00:00:00Z', 'Senior Quality Engineer', 13, 'Patty Gallichan');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (14, 'Dukey Hurt', '2025-09-29T00:00:00Z', 'Payment Adjustment Coordinator', 14, 'Octavius Flatt');insert into doctors (Id, Name, WorkTime, SpecializationName, PatientsId, PatientsName) values (15, 'Fay Novichenko', '2025-09-29T00:00:00Z', 'Database Administrator I', 15, 'Alice Sanderson');");
            migrationBuilder.Sql("");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE doctors");
        }
    }
}
