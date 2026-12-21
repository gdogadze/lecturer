// 03 — Pipe: მწარმოებელი (writer) და მომხმარებელი (reader) ერთდროულად
using System.IO.Pipelines;
using System.Text;
Console.OutputEncoding = System.Text.Encoding.UTF8;   // ქართული ტექსტი Windows ტერმინალშიც გამოჩნდეს

var pipe = new Pipe();

Task producer = Task.Run(async () =>
{
    for (int i = 1; i <= 5; i++)
    {
        byte[] data = Encoding.UTF8.GetBytes($"შეტყობინება {i}\n");
        await pipe.Writer.WriteAsync(data);          // ჩავწერეთ და "გადავცით" მკითხველს
        Console.WriteLine($"[writer] გაიგზავნა {i}");
        await Task.Delay(300);                       // ვითომ ქსელიდან ნელა მოდის
    }
    await pipe.Writer.CompleteAsync();               // მეტი მონაცემი აღარ იქნება
});

Task consumer = Task.Run(async () =>
{
    while (true)
    {
        ReadResult result = await pipe.Reader.ReadAsync();
        foreach (var segment in result.Buffer)
            Console.Write($"[reader] მივიღე: {Encoding.UTF8.GetString(segment.Span)}");
        pipe.Reader.AdvanceTo(result.Buffer.End);
        if (result.IsCompleted) break;
    }
    await pipe.Reader.CompleteAsync();
});

await Task.WhenAll(producer, consumer);
Console.WriteLine("დასრულდა.");
