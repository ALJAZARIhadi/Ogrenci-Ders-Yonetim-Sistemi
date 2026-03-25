namespace EDUTRACK.Models
{
    public class Enrollment
    {
        public int StudentId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
    }
}