using System;
using System.Collections.Generic;
using System.Globalization;

namespace Statue.Core
{
    public sealed class Navigation<T> where T : struct, Enum
    {
        private readonly Stack<T> history = new Stack<T>();
        public T Current { get; private set; }

        public Navigation(T initial) => Current = initial;

        public void Open(T screen)
        {
            if (EqualityComparer<T>.Default.Equals(screen, Current))
                return;
            history.Push(Current);
            Current = screen;
        }

        public bool Back()
        {
            if (history.Count == 0)
                return false;
            Current = history.Pop();
            return true;
        }

        public void Reset(T screen)
        {
            history.Clear();
            Current = screen;
        }
    }

    public interface IGamePreferences
    {
        bool Read(string key, bool fallback);
        void Write(string key, bool value);
    }

    public sealed class LocalText
    {
        private readonly IReadOnlyDictionary<string, string> translations;
        private readonly CultureInfo culture;

        public LocalText(CultureInfo culture, IReadOnlyDictionary<string, string> translations = null)
        {
            this.culture = culture ?? CultureInfo.InvariantCulture;
            this.translations = translations;
        }

        public string Get(string key, string fallback, params object[] values)
        {
            var pattern = translations != null && translations.TryGetValue(key, out var translated) &&
                !string.IsNullOrWhiteSpace(translated) ? translated : fallback;
            if (values.Length == 0)
                return pattern;
            try { return string.Format(culture, pattern, values); }
            catch (FormatException) { return string.Format(culture, fallback, values); }
        }
    }

    public readonly struct LocalEvent
    {
        public string Name { get; }
        public string Detail { get; }

        public LocalEvent(string name, string detail)
        {
            Name = name;
            Detail = detail;
        }
    }

    public sealed class LocalEventHistory : IAnalytics
    {
        private readonly Queue<LocalEvent> events;
        private readonly int capacity;

        public LocalEventHistory(int capacity = 32)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            this.capacity = capacity;
            events = new Queue<LocalEvent>(capacity);
        }

        public void Track(string eventName, string detail = "")
        {
            if (string.IsNullOrWhiteSpace(eventName))
                return;
            if (events.Count == capacity)
                events.Dequeue();
            events.Enqueue(new LocalEvent(eventName, detail));
        }

        public LocalEvent[] Snapshot() => events.ToArray();
    }

    public interface IHaptics
    {
        void Completion();
    }
}
