using System;

namespace Example.Infrastruture.Notification
{
    public class Notification
    {
        public Notification(Guid entity, string key, string value)
        {
            Entity = entity;
            Key = key;
            Value = value;
        }

        public Guid Entity { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }
    }
}