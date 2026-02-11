using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Example.Infrastruture.Notification
{
    public abstract class Notifiable
    {
        private List<Notification> _notifications;

        protected Notifiable()
        {
            ClassGuid = Guid.NewGuid();
            _notifications = new List<Notification>();
        }

        protected internal Guid ClassGuid { get; }

        [IgnoreDataMember]
        public IReadOnlyCollection<Notification> Notifications => _notifications;

        public void AddNotification(Notification notification)
        {
            if (notification != null)
                _notifications.Add(notification);
        }

        public void AddNotifications(IReadOnlyCollection<Notification> notifications)
        {
            _notifications.AddRange(notifications);
        }

        public void ClearNotification()
        {
            _notifications = new List<Notification>();
        }

        public bool HasNotifications()
        {
            return !_notifications.Any();
        }
    }
}