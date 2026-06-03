using System.Text.Json;

namespace StudyAssistant;

class Program {
    static StudyPlan CreateStudyPlan() {
        string jsonText = File.ReadAllText("data.json");
        
        JsonSerializerOptions options = new JsonSerializerOptions {
            PropertyNameCaseInsensitive = true
        };
        
        StudyPlan data = JsonSerializer.Deserialize<StudyPlan>(jsonText, options);
        
        return data;
    }
    
    static void Main(string[] args) {
        StudyPlan data = CreateStudyPlan();
        Scheduler sr = new Scheduler(data.Tasks);
        sr.SortTasks();
        foreach (TaskItem task in sr.Tasks) {
            Console.WriteLine(task.ToString());
        }
        
        Console.ReadKey();
    }
}