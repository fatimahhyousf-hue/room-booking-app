using System;
using System.Collections.Generic;
using System.Timers;

namespace MeetingRoomBooking.Services
{
    public class NotificationService
    {
        public event Action OnChange;
        public List<NotificationMessage> Notifications { get; } = new();

        public void ShowNotification(string message, int durationInSeconds = 5)
        {
            var notification = new NotificationMessage
            {
                Id = Guid.NewGuid(),
                Message = message,
                Duration = durationInSeconds
            };

            Notifications.Add(notification);
            NotifyStateChanged();

            var timer = new System.Timers.Timer(durationInSeconds * 1000);
            timer.Elapsed += (s, e) =>
            {
                RemoveNotification(notification.Id);
                timer.Dispose();
            };
            timer.AutoReset = false;
            timer.Start();
        }

        private void RemoveNotification(Guid id)
        {
            var notification = Notifications.Find(n => n.Id == id);
            if (notification != null)
            {
                Notifications.Remove(notification);
                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }

    public class NotificationMessage
    {
        public Guid Id { get; set; }
        public string Message { get; set; }
        public int Duration { get; set; }
    }
}
