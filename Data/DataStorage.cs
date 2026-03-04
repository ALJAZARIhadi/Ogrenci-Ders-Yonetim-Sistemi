using EDUTRACK.Models;

public static class DataStorage
{
    // الشرط 3.2: استخدام List للقوائم الديناميكية
    public static List<Student> Students = new List<Student>();
    public static List<EducationModule> Modules = new List<EducationModule>();

    // الشرط 3.3: استخدام Dictionary للربط السريع (ID الطالب -> بيانات أدائه)
    public static Dictionary<int, Performance> PerformanceRecords = new Dictionary<int, Performance>();
}