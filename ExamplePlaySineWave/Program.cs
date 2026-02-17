using System.Runtime.InteropServices;
using PipeWireSharp;

const int SampleRate = 44100;
const int ToneFrequency = 440;
const double Volume = 0.7;

double accumulator = 0;

Console.WriteLine($"Playing {ToneFrequency} Hz tone. Press enter to exit.");

using var context = new PipeWireContext();

using var stream = context.CreateStream(
    new PipeWireStreamOptions(
        Name: "SineWave",
        Format: BitConverter.IsLittleEndian ? SpaAudioFormat.F32_LE : SpaAudioFormat.F32_BE,
        Rate: 44100,
        Channels: 1,
        WriteData: GenerateTone
    )
);

stream.SetActive(true);

Console.ReadLine();

int GenerateTone(Span<byte> buffer)
{
    var frames = MemoryMarshal.Cast<byte, float>(buffer);

    for (int i = 0; i < frames.Length; i++)
    {
        accumulator += Math.PI * 2 * ToneFrequency / SampleRate;
        if (accumulator >= Math.PI * 2)
            accumulator -= Math.PI * 2;

        frames[i] = (float)(Math.Sin(accumulator) * Volume);
    }

    return frames.Length * sizeof(float);
}
