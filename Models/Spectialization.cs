namespace MedCare_Project_Lec012.Models
{
    public class Spectialization
    {
        public int Id{ get; set; }
        public string Name { get; set; }
        public List<Doctor> Doctors { get; set; }
    }
}
