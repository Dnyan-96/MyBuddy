namespace MyBuddy.Models;

public class NoteItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string Tag { get; set; } = "General"; // e.g., Shortcut, Recent, Work
    public string Priority { get; set; } = "Productive"; // High Priority, Productive, Casual
    public string AccentColor { get; set; } = "#E5D9FF"; // Soft pastel card tint
    public bool IsShortcut { get; set; } = false;
}

public class TaskItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public DateTime DueDate { get; set; } = DateTime.Today;
    public string Priority { get; set; } = "High Priority";
}

public class CalendarEvent
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string DateKey { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");
    public string StartTime { get; set; } = "09:00 AM";
    public string EndTime { get; set; } = "10:00 AM";
    public string ColorTheme { get; set; } = "pink"; // pink, blue, purple
}

public class UserProfile
{
    public string Id { get; set; } = "default";
    public string DisplayName { get; set; } = "J.Snow";
    public string ScratchPad { get; set; } = "";
    public int SetupProgress { get; set; } = 80;
}