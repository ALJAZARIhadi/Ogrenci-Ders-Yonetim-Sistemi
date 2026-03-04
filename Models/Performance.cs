namespace EDUTRACK.Models
{
    public class Performance
    {
        public double AverageGrade { get; set; }
        public double AttendancePercentage { get; set; }
        
        // الشرط 3.1: استخدام Array للبيانات الثابتة
        public static readonly string[] SuccessLevels = { "Zayıf", "Orta", "İyi", "Mükemmel" };

        public string SuccessLevel { get; set; } = string.Empty;
    }
}