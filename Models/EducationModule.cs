namespace EDUTRACK.Models
{
    public class EducationModule
    {
        public string ModuleCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public int DurationHours { get; set; }
        public string Level { get; set; } = string.Empty;
    }
}