using Microsoft.JSInterop;
using MyBuddy.Models;

namespace MyBuddy.Services;

public class BuddyStorageService
{
    private readonly IJSRuntime _js;

    public BuddyStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<List<NoteItem>> GetNotesAsync()
    {
        var notes = await _js.InvokeAsync<List<NoteItem>>("myBuddyDb.getAll", "notes");
        if (notes.Count == 0)
        {
            notes = new List<NoteItem>
            {
                new NoteItem
                {
                    Title = "Sketch One UIScreen..",
                    Body = "Four app project unfinished..",
                    Priority = "High Priority",
                    Tag = "Shortcut",
                    IsShortcut = true,
                    AccentColor = "#EFE9FF"
                },
                new NoteItem
                {
                    Title = "Review yesterday's designs..",
                    Body = "There are many questions about..",
                    Priority = "Productive",
                    Tag = "Recent",
                    AccentColor = "#E6F4FF"
                }
            };
            foreach (var note in notes) await SaveNoteAsync(note);
        }
        return notes.OrderByDescending(n => n.CreatedAt).ToList();
    }

    public Task SaveNoteAsync(NoteItem note) =>
        _js.InvokeVoidAsync("myBuddyDb.put", "notes", note).AsTask();

    public Task DeleteNoteAsync(string id) =>
        _js.InvokeVoidAsync("myBuddyDb.delete", "notes", id).AsTask();

    public async Task<List<TaskItem>> GetTasksAsync() =>
        await _js.InvokeAsync<List<TaskItem>>("myBuddyDb.getAll", "tasks");

    public Task SaveTaskAsync(TaskItem task) =>
        _js.InvokeVoidAsync("myBuddyDb.put", "tasks", task).AsTask();

    public async Task<List<CalendarEvent>> GetEventsAsync()
    {
        var events = await _js.InvokeAsync<List<CalendarEvent>>("myBuddyDb.getAll", "events");
        if (events.Count == 0)
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            events = new List<CalendarEvent>
            {
                new CalendarEvent { Title = "60min Push-up & Stretching Exercise..", DateKey = today, StartTime = "08:30 AM", EndTime = "09:30 AM", ColorTheme = "pink" },
                new CalendarEvent { Title = "Schedule Client Meeting..", DateKey = today, StartTime = "11:31 AM", EndTime = "01:00 PM", ColorTheme = "blue" },
                new CalendarEvent { Title = "Share Concepts with Dev..", DateKey = today, StartTime = "02:30 PM", EndTime = "04:30 PM", ColorTheme = "purple" }
            };
            foreach (var ev in events) await SaveEventAsync(ev);
        }
        return events;
    }

    public Task SaveEventAsync(CalendarEvent ev) =>
        _js.InvokeVoidAsync("myBuddyDb.put", "events", ev).AsTask();

    public async Task<UserProfile> GetProfileAsync()
    {
        var profiles = await _js.InvokeAsync<List<UserProfile>>("myBuddyDb.getAll", "profile");
        if (profiles.Count == 0)
        {
            var defaultProfile = new UserProfile();
            await SaveProfileAsync(defaultProfile);
            return defaultProfile;
        }
        return profiles[0];
    }

    public Task SaveProfileAsync(UserProfile profile) =>
        _js.InvokeVoidAsync("myBuddyDb.put", "profile", profile).AsTask();
}