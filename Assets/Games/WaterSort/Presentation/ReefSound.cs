using System;

namespace Statue.WaterSort
{
    public enum ReefCue
    {
        Selection,
        Pour,
        Completion
    }

    public static class ReefSound
    {
        public const int SampleRate = 22050;
        private const double FullCycle = 2 * Math.PI;

        public static float[] CreateSamples(ReefCue cue)
        {
            switch (cue)
            {
                case ReefCue.Selection:
                    return Render(0.09, 0.008, 0.065, time =>
                        0.14 * Math.Sin(FullCycle * time * (690 - 1200 * time)) +
                        0.035 * Math.Sin(FullCycle * time * 1050));
                case ReefCue.Pour:
                    return RenderPour();
                case ReefCue.Completion:
                    return Render(0.52, 0.012, 0.15, time =>
                        Chime(time, 392) + Chime(time - 0.075, 523.25) + Chime(time - 0.15, 659.25));
                default:
                    throw new ArgumentOutOfRangeException(nameof(cue));
            }
        }

        private static float[] RenderPour()
        {
            uint randomState = 0x21ACEB49;
            double fastFilter = 0;
            double slowFilter = 0;
            return Render(0.34, 0.035, 0.12, time =>
            {
                randomState ^= randomState << 13;
                randomState ^= randomState >> 17;
                randomState ^= randomState << 5;
                double noise = 2.0 * randomState / uint.MaxValue - 1.0;
                fastFilter += (noise - fastFilter) * 0.24;
                slowFilter += (noise - slowFilter) * 0.035;
                double ripple = 0.76 + 0.24 * Math.Sin(FullCycle * time * 19);
                double bubble = 0.025 * Math.Sin(FullCycle * time * (240 + 140 * time));
                return ripple * (0.30 * (fastFilter - slowFilter) + bubble);
            });
        }

        private static double Chime(double time, double frequency)
        {
            if (time < 0)
                return 0;

            double phase = FullCycle * time * frequency;
            double envelope = Math.Min(time / 0.016, 1) * Math.Exp(-9 * time);
            return envelope * (0.11 * Math.Sin(phase) + 0.024 * Math.Sin(phase * 2));
        }

        private static float[] Render(double duration, double attack, double release, Func<double, double> voice)
        {
            var samples = new float[(int)Math.Round(duration * SampleRate)];
            for (int index = 0; index < samples.Length; index++)
            {
                double time = (double)index / SampleRate;
                double remaining = (double)(samples.Length - index - 1) / SampleRate;
                double edge = Math.Min(1, Math.Min(time / attack, remaining / release));
                double envelope = edge * edge * (3 - 2 * edge);
                samples[index] = (float)(voice(time) * envelope);
            }

            return samples;
        }
    }
}
