namespace StudyAssistant;

public class StudyPlan {
    public double DailyAvailableStudyHours { get; set; }
    public List<TaskItem> Tasks { get; set; }
    
    public StudyPlan(double dailyAvailableStudyHours, List<TaskItem> tasks) {
        DailyAvailableStudyHours = dailyAvailableStudyHours;
        Tasks = tasks;
    }
}