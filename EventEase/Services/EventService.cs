using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private List<EventModel> _events = new()
        {
            new EventModel { Id = 1, Title = "Tech Summit 2026", Date = DateTime.Now.AddDays(5), Location = "Bangalore", MaxAttendees = 100, CurrentAttendees = 85 },
            new EventModel { Id = 2, Title = "AI Workshop", Date = DateTime.Now.AddDays(12), Location = "Hyderabad", MaxAttendees = 50, CurrentAttendees = 10 },
            new EventModel { Id = 3, Title = "Cloud Expo", Date = DateTime.Now.AddDays(20), Location = "Online", MaxAttendees = 500, CurrentAttendees = 420 }
        };

        private Dictionary<int, List<string>> _eventAttendees = new()
        {
            { 1, new List<string> { "Alice", "Bob", "Charlie" } },
            { 2, new List<string> { "David" } },
            { 3, new List<string> { "Eve", "Frank" } }
        };

        public event Action? OnEventsChanged;

        public List<EventModel> GetEvents() => _events;

        public List<string> GetAttendeesForEvent(int eventId) 
        {
            return _eventAttendees.TryGetValue(eventId, out var attendees) ? attendees : new List<string>();
        }

        public void RegisterAttendee(int eventId, string userName)
        {
            var ev = _events.FirstOrDefault(e => e.Id == eventId);
            if (ev != null && ev.CurrentAttendees < ev.MaxAttendees)
            {
                if (!_eventAttendees.ContainsKey(eventId))
                {
                    _eventAttendees[eventId] = new List<string>();
                }
                
                if (!_eventAttendees[eventId].Contains(userName))
                {
                    _eventAttendees[eventId].Add(userName);
                    ev.CurrentAttendees++;
                    OnEventsChanged?.Invoke();
                }
            }
        }

        public void UpdateEvent(EventModel updatedEvent)
        {
            var index = _events.FindIndex(e => e.Id == updatedEvent.Id);
            if (index != -1)
            {
                _events[index] = updatedEvent;
                OnEventsChanged?.Invoke();
            }
        }
    }
}
