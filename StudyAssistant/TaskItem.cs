using System;

namespace StudyAssistant;

public class TaskItem {
    public int Id { get; set; }
    public required string Title { get; set; } 
    public required string Subject { get; set; }
    public double EstimatedHours { get; set; }
    public DateTime Deadline { get; set; }
    public int UserId { get; set; }
    public required User User { get; set; }
}