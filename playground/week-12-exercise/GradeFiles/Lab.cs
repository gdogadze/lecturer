using System.Buffers;
using System.IO.Pipelines;
using System.Text;

namespace GradeFiles;

public static class Lab
{
    public static async Task<int> CountPassedAsync(string path)
    {
        await using FileStream stream = File.OpenRead(path);
        PipeReader reader = PipeReader.Create(stream);
        int passed = 0;

        try
        {
            while (true)
            {
                ReadResult result = await reader.ReadAsync();
                ReadOnlySequence<byte> buffer = result.Buffer;

                while (TryReadLine(ref buffer, out ReadOnlySequence<byte> line))
                {
                    if (ScoreOf(line) >= 51) passed++;
                }

                if (result.IsCompleted)
                {
                    if (buffer.Length > 0 && ScoreOf(buffer) >= 51) passed++;
                    reader.AdvanceTo(buffer.End);
                    break;
                }

                reader.AdvanceTo(buffer.Start, buffer.End);
            }
        }
        finally
        {
            await reader.CompleteAsync();
        }

        return passed;
    }

    static bool TryReadLine(ref ReadOnlySequence<byte> buffer, out ReadOnlySequence<byte> line)
    {
        SequencePosition? position = buffer.PositionOf((byte)'\n');
        if (position is null)
        {
            line = default;
            return false;
        }

        line = buffer.Slice(0, position.Value);
        buffer = buffer.Slice(buffer.GetPosition(1, position.Value));
        return true;
    }

    static int ScoreOf(ReadOnlySequence<byte> line)
    {
        string text = Encoding.UTF8.GetString(line.ToArray()).Trim();
        int space = text.LastIndexOf(' ');
        return int.Parse(text[(space + 1)..]);
    }
}
