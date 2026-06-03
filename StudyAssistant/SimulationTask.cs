namespace StudyAssistant;

public class SimulationTask {
    private TaskItem _originalTask;
    private StudyPlan _studyPlan;

    public string Title {
        get {
            return _originalTask.Title;
        }
    }

    public DateTime Deadline {
        get {
            return _originalTask.Deadline;
        }
    }

    public double RemainingDailyStudyHours {
        get {
            return _studyPlan.DailyAvailableStudyHours;
        }
    }
    
    public SimulationTask(TaskItem task) {
        _originalTask = task;
    }
}