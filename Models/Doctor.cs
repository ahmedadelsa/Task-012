namespace MedCare_Project_Lec012.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime WorkTime { get; set; }
        public List<Patient> Patients { get; set; }
        public int PatientId { get; set; }             
        public Spectialization Spectialization { get; set; }
        public string SpecializationName { get; set; }  
    }
}
