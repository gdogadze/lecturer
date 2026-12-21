// 02 — System.IO.Pipelines: დიდი ლოგ-ფაილის დამუშავება ხაზ-ხაზ
using System.Buffers;
using System.IO.Pipelines;
using System.Text;
Console.OutputEncoding = System.Text.Encoding.UTF8;   // ქართული ტექსტი Windows ტერმინალშიც გამოჩნდეს

// 1) ვქმნით სატესტო ლოგს (200 000 ხაზი)
const string logPath = "server.log";
await using (var w = new StreamWriter(logPath))
    for (int i = 0; i < 200_000; i++)
        await w.WriteLineAsync(i % 1000 == 0 ? $"ERROR request {i} failed" : $"INFO request {i} ok");

// 2) ვკითხულობთ PipeReader-ით
await using FileStream file = File.OpenRead(logPath);
PipeReader reader = PipeReader.Create(file);

long lines = 0, errors = 0;
byte[] errorWord = Encoding.UTF8.GetBytes("ERROR");

while (true)
{
    ReadResult result = await reader.ReadAsync();
    ReadOnlySequence<byte> buffer = result.Buffer;

    // ამოვჭრათ ყველა სრული ხაზი, რაც ბუფერშია
    while (TryReadLine(ref buffer, out ReadOnlySequence<byte> line))
    {
        lines++;
        if (StartsWith(line, errorWord)) errors++;
    }

    // ვეუბნებით პაიპს: "ეს ნაწილი დავამუშავე, ეს კი (დაუსრულებელი ხაზი) ჯერ მჭირდება"
    reader.AdvanceTo(buffer.Start, buffer.End);

    if (result.IsCompleted) break;
}
await reader.CompleteAsync();

Console.WriteLine($"ხაზები: {lines}, შეცდომები: {errors}");

static bool TryReadLine(ref ReadOnlySequence<byte> buffer, out ReadOnlySequence<byte> line)
{
    SequencePosition? pos = buffer.PositionOf((byte)'\n');
    if (pos == null) { line = default; return false; }
    line = buffer.Slice(0, pos.Value);
    buffer = buffer.Slice(buffer.GetPosition(1, pos.Value));
    return true;
}

static bool StartsWith(ReadOnlySequence<byte> line, byte[] prefix)
{
    if (line.Length < prefix.Length) return false;
    var reader = new SequenceReader<byte>(line);
    return reader.IsNext(prefix, advancePast: false);
}
