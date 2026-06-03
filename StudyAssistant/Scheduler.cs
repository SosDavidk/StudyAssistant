namespace StudyAssistant;

public class Scheduler {
    public List<TaskItem> Tasks { get; private set; }
    
    public Scheduler(List<TaskItem> tasks) {
        Tasks = tasks;
    }
    
    public void SortTasks() {
        Tasks = Tasks.OrderBy(item => item.Deadline).ToList();
    }

    public void GenerateSchedule() {
        DateTime currentDate = DateTime.Now.Date;
        
        foreach (TaskItem task in Tasks) {
            SimulationTask sTask = new SimulationTask(task);
            while (sTask.RemainingDailyStudyHours > 0) {
                if (task.EstimatedHours <= sTask.RemainingDailyStudyHours) {
                    //levonja az orakat es elmenti a befejezett taskot
                    //feladat ideje = 0
                }
            }
        }
    }
}