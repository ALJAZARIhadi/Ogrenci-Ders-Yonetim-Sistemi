using System.Collections.Generic;
using EDUTRACK.Models;

namespace EDUTRACK.Data
{
    public static class DataStorage
    {
        public static string[] PerformanceLevels = new string[] { "Zayıf", "Orta", "İyi", "Mükemmel" };

        
        public static List<Student> Students = new List<Student>(); 
        public static List<CourseModule> Modules = new List<CourseModule>(); 

        
        public static List<Enrollment> Enrollments = new List<Enrollment>();

        public static Dictionary<int, Performance> Performances = new Dictionary<int, Performance>();
    }
}