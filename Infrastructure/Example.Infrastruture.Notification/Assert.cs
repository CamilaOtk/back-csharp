using System;
using System.Text.RegularExpressions;

namespace Example.Infrastruture.Notification
{
    public static class Assert
    {
        public static void Length(string text, int min, int max, Guid entity, string key, string val)
        {
            if (string.IsNullOrEmpty(text))
            {
                Runtime.AddNotification(new Notification(entity, key, val));
                return;
            }

            var length = text.Trim().Length;

            if (length < min || length > max)
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void Matches(string pattern, string text, Guid entity, string key, string val)
        {
            var regex = new Regex(pattern);

            if (!regex.IsMatch(text))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void NotEmpty(string text, Guid entity, string key, string val)
        {
            //if (string.IsNullOrEmpty(text))
            //Runtime.AddNotification(new Notification(entity, key, val));

            if (string.IsNullOrWhiteSpace(text))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsNotNull(object obj, Guid entity, string key, string val)
        {
            if (obj == null)
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsNull(object obj, Guid entity, string key, string val)
        {
            if (obj != null)
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsTrue(bool obj, Guid entity, string key, string val)
        {
            if (!obj)
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void AreEquals(string text, string match, Guid entity, string key, string val)
        {
            if (!(text == match))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsGreaterThan(int value1, int value2, Guid entity, string key, string val)
        {
            if (!(value1 > value2))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsGreaterThan(decimal value1, decimal value2, Guid entity, string key, string val)
        {
            if (!(value1 > value2))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsGreaterOrEqualThan(int value1, int value2, Guid entity, string key, string val)
        {
            if (!(value1 >= value2))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsGreaterOrEqualThan(decimal value1, decimal value2, Guid entity, string key, string val)
        {
            if (!(value1 >= value2))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void Contains(decimal number, decimal min, decimal max, Guid entity, string key, string val)
        {
            if (!(number >= min && number <= max))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void RegexMatch(string value, string regex, Guid entity, string key, string val)
        {
            if (!Regex.IsMatch(value, regex, RegexOptions.IgnoreCase))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void GuidIsNotEmpty(Guid value, Guid entity, string key, string val)
        {
            if (value == Guid.Empty)
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void EmailIsValid(string email, Guid entity, string key, string val)
        {
            if (string.IsNullOrEmpty(email))
            {
                Runtime.AddNotification(new Notification(entity, key, val));
                return;
            }

            var emailRegex =
                @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z";

            if (!Regex.IsMatch(email, emailRegex, RegexOptions.IgnoreCase))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void UrlIsValid(string url, Guid entity, string key, string val)
        {
            if (string.IsNullOrEmpty(url))
            {
                Runtime.AddNotification(new Notification(entity, key, val));
                return;
            }

            var regex = @"^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$";

            if (!Regex.IsMatch(url, regex, RegexOptions.IgnoreCase))
                Runtime.AddNotification(new Notification(entity, key, val));
        }

        public static void IsValidGuid(Guid guid, Guid entity, string key, string val)
        {
            if (guid == null)
            {
                Runtime.AddNotification(new Notification(entity, key, val));
                return;
            }

            if (guid.ToString() == "00000000-0000-0000-0000-000000000000")
                Runtime.AddNotification(new Notification(entity, key, val));
        }
    }
}