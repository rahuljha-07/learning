using System;
using System.Threading;

namespace Statue.WaterSort
{
    /// <summary>The original Glass Shallows score. Renders a seamless four-chord ambient loop.</summary>
    public static class ReefMusicScore
    {
        private const double Cycle = 2 * Math.PI;
        private const int ChordSeconds = 8;
        private static readonly int[][] Chords =
        {
            new[] { 45, 52, 59, 64 },
            new[] { 41, 48, 55, 64 },
            new[] { 48, 55, 62, 67 },
            new[] { 43, 50, 57, 62 }
        };
        private static readonly int[][] Motifs =
        {
            new[] { 76, 71, 74 },
            new[] { 72, 76, 79 },
            new[] { 79, 74, 76 },
            new[] { 74, 69, 71 }
        };
        private static readonly double[] Entrances = { 1.37, 3.69, 6.19 };
        public const int SampleRate = 22050;
        public const int Duration = 32;

        public static float[] CreateSamples(CancellationToken cancellation = default)
        {
            cancellation.ThrowIfCancellationRequested();
            var samples = new float[SampleRate * Duration];
            var chords = Frequencies(Chords);
            var motifs = Frequencies(Motifs);
            int phraseSamples = ChordSeconds * SampleRate;
            for (int chord = 0; chord < chords.Length; chord++)
            {
                int previous = (chord + chords.Length - 1) % chords.Length;
                int start = chord * phraseSamples;
                for (int offset = 0; offset < phraseSamples; offset++)
                {
                    if (offset % 2048 == 0)
                        cancellation.ThrowIfCancellationRequested();

                    double time = (double)offset / SampleRate;
                    double blend = Ease(Math.Min(1, time / 2.4));
                    double value = Pad(chords[chord], time) * blend;
                    if (blend < 1)
                        value += Pad(chords[previous], time + ChordSeconds) * (1 - blend);
                    value += Bells(motifs[chord], time) + Bells(motifs[previous], time + ChordSeconds);
                    samples[start + offset] = (float)value;
                }
            }
            return samples;
        }

        private static double Pad(double[] frequencies, double time)
        {
            double fundamental = Math.Sin(Cycle * time * frequencies[0]);
            double voice = .040 * fundamental;
            for (int i = 1; i < frequencies.Length; i++)
            {
                double phase = Cycle * time * frequencies[i] + .63 * i;
                double vibrato = .12 * Math.Sin(Cycle * time * (.19 + .025 * i));
                double swell = .68 + .24 * Math.Sin(time * (1.33 + i * .27) + i * .78);
                voice += swell * (.021 * Math.Sin(phase + vibrato) + .006 * Math.Sin(phase * 2 - vibrato));
            }
            return voice;
        }

        private static double Bells(double[] pitches, double time)
        {
            double output = 0;
            for (int note = 0; note < Entrances.Length; note++)
            {
                double age = time - Entrances[note];
                if (age < 0 || age >= 2.5)
                    continue;

                double phase = Cycle * age * pitches[note];
                double attack = Ease(Math.Min(1, age / .08));
                double tail = Math.Exp(-age * 2.7) * Ease(Math.Min(1, (2.5 - age) * 7));
                output += attack * tail * (.047 * Math.Sin(phase) + .010 * Math.Sin(phase * 2.018));
            }
            return output;
        }

        private static double Ease(double value) => value * value * (3 - 2 * value);

        private static double[][] Frequencies(int[][] notes)
        {
            var frequencies = new double[notes.Length][];
            for (int i = 0; i < notes.Length; i++)
                frequencies[i] = Array.ConvertAll(notes[i], note => 440 * Math.Pow(2, (note - 69) / 12.0));
            return frequencies;
        }
    }
}
