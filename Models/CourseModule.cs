using System.Text.Json.Serialization;

namespace EDUTRACK.Models
{
    public class CourseModule
    {
        [JsonPropertyName("moduleCode")]
        public string ModuleCode { get; set; } = string.Empty;

        [JsonPropertyName("moduleName")]
        public string ModuleName { get; set; } = string.Empty;

        [JsonPropertyName("durationHours")]
        public int DurationHours { get; set; }

        [JsonPropertyName("level")]
        public string Level { get; set; } = string.Empty;
    }
}