namespace StudyAssistant;

public class TaskItem {
    private int _id;
    public int Id {
        get { return _id; }
        private set { _id = value; }
    }
    
    public string Title { get; set; }
    public string Subject { get; set; }
    public double EstimatedHours { get; set; }
    public DateTime Deadline { get; set; }
    
    public TaskItem(int id, string title, string subject, double estimatedHours, DateTime deadline) {
        _id = id;
        Title = title;
        Subject = subject;
        EstimatedHours = estimatedHours;
        Deadline = deadline;
    }

    public override string ToString() {
        return $"{Id} --> {Title}, {Subject}, {EstimatedHours}, {Deadline}";
    }
}