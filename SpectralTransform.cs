using System;
using System.Linq;
using NAudio.Dsp;

namespace SonicDiff.Showcase;

public static class SpectralTransform
{
    private const int FftSize = 4096;
    private const int FftExponent = 12;

    public static double[] GetMagnitudes(ReadOnlySpan<float> samples)
    {
        if (samples.Length != FftSize)
        {
            throw new ArgumentException($"A {FftSize}-sample frame is required.", nameof(samples));
        }

        var data = new Complex[FftSize];
        for (var index = 0; index < FftSize; index++)
        {
            var hann = 0.5 * (1 - Math.Cos(2 * Math.PI * index / (FftSize - 1)));
            data[index].X = (float)(samples[index] * hann);
        }

        FastFourierTransform.FFT(true, FftExponent, data);
        var magnitudes = new double[FftSize / 2 + 1];
        for (var index = 0; index < magnitudes.Length; index++)
        {
            magnitudes[index] = Math.Sqrt(data[index].X * data[index].X + data[index].Y * data[index].Y);
        }

        return magnitudes;
    }

    public static double EstimateCutoff(double[] magnitudes, int sampleRate)
    {
        ArgumentNullException.ThrowIfNull(magnitudes);
        if (sampleRate <= 0 || magnitudes.Length != FftSize / 2 + 1)
        {
            throw new ArgumentException("A valid sample rate and 4096-point spectrum are required.");
        }

        var nyquist = sampleRate / 2.0;
        if (nyquist <= 14000)
        {
            return nyquist;
        }

        var binHz = sampleRate / (double)FftSize;
        var referenceStart = (int)(8000 / binHz);
        var referenceEnd = Math.Min(magnitudes.Length - 1, (int)(14000 / binHz));
        var reference = magnitudes.Skip(referenceStart).Take(referenceEnd - referenceStart + 1).Average();
        if (reference <= 1e-12)
        {
            return nyquist;
        }

        var windowBins = Math.Max(1, (int)Math.Round(600 / binHz));
        var startBin = (int)(14000 / binHz);
        for (var start = startBin; start + windowBins < magnitudes.Length; start += Math.Max(1, windowBins / 2))
        {
            var average = magnitudes.Skip(start).Take(windowBins).Average();
            if (average < reference * 0.045)
            {
                return Math.Min(nyquist, start * binHz);
            }
        }

        return nyquist;
    }
}
