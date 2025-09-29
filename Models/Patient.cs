namespace MedCare_Project_Lec012.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name  { get; set; }
        public string disease { get; set; }
        public DateTime checkTime { get; set; }
        public Doctor Doctor { get; set; }
    }
}
