using System;
using System.Globalization;

namespace Statue.Core
{
    // The ordered choices, epoch and seed define one stable schedule version.
    public sealed class DailySchedule
    {
        private const string DayFormat = "yyyy-MM-dd";
        private readonly DateTime epoch;
        private readonly int choiceCount;
        private readonly int offset;
        private readonly int stride;

        public DailySchedule(DateTimeOffset epoch, int choiceCount, int seed)
        {
            if (choiceCount < 1)
                throw new ArgumentOutOfRangeException(nameof(choiceCount));

            this.epoch = epoch.UtcDateTime.Date;
            this.choiceCount = choiceCount;
            uint normalizedSeed = unchecked((uint)seed);
            offset = (int)(normalizedSeed % (uint)choiceCount);
            stride = (int)(normalizedSeed / (uint)choiceCount % (uint)choiceCount) + 1;
            while (GreatestCommonDivisor(stride, choiceCount) != 1)
                stride++;
        }

        public int AvailableDays(DateTimeOffset now) =>
            Math.Max(0, (now.UtcDateTime.Date - epoch).Days + 1);

        public string DayAt(DateTimeOffset now, int daysAgo = 0)
        {
            if (daysAgo < 0 || daysAgo >= AvailableDays(now))
                return null;

            return now.UtcDateTime.Date.AddDays(-daysAgo).ToString(DayFormat, CultureInfo.InvariantCulture);
        }

        public bool TryGetIndex(string day, DateTimeOffset now, out int index)
        {
            index = -1;
            if (!TryGetDayOffset(day, out int dayOffset) || dayOffset >= AvailableDays(now))
                return false;

            index = IndexAt(dayOffset);
            return true;
        }

        public bool TryGetIndex(string day, out int index)
        {
            index = -1;
            if (!TryGetDayOffset(day, out int dayOffset))
                return false;

            index = IndexAt(dayOffset);
            return true;
        }

        private bool TryGetDayOffset(string day, out int dayOffset)
        {
            dayOffset = -1;
            if (!DateTime.TryParseExact(day, DayFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
                return false;

            dayOffset = (date - epoch).Days;
            return dayOffset >= 0;
        }

        private int IndexAt(int dayOffset) => (int)((offset + (long)dayOffset * stride) % choiceCount);

        private static int GreatestCommonDivisor(int a, int b)
        {
            while (b != 0)
            {
                int remainder = a % b;
                a = b;
                b = remainder;
            }

            return a;
        }
    }
}
