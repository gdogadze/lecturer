// 04 — "მინი-HDFS": ფაილს ვჭრით ბლოკებად და ვინახავთ რამდენიმე "კვანძზე" რეპლიკაციით
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

const int BlockSize = 64 * 1024;   // ნამდვილ HDFS-ში ბლოკი 128 MB-ია, აქ 64 KB
const int Replication = 2;         // თითო ბლოკის ასლების რაოდენობა
string[] nodes = ["node1", "node2", "node3"];   // ჩვენი "DataNode"-ები (უბრალოდ საქაღალდეები)

foreach (var n in nodes) { if (Directory.Exists(n)) Directory.Delete(n, true); Directory.CreateDirectory(n); }

// სატესტო ფაილი (~300 KB)
var original = Encoding.UTF8.GetBytes(string.Concat(Enumerable.Range(0, 20_000).Select(i => $"row {i}\n")));
File.WriteAllBytes("bigfile.txt", original);

// "NameNode": მეტამონაცემები — რომელი ბლოკი რომელ კვანძებზე დევს
var nameNode = new List<(int Block, string[] Nodes)>();

// ჩაწერა
int blockCount = (original.Length + BlockSize - 1) / BlockSize;
for (int b = 0; b < blockCount; b++)
{
    var chunk = original.AsSpan(b * BlockSize, Math.Min(BlockSize, original.Length - b * BlockSize)).ToArray();
    var targets = Enumerable.Range(0, Replication).Select(r => nodes[(b + r) % nodes.Length]).ToArray();
    foreach (var node in targets)
        File.WriteAllBytes(Path.Combine(node, $"blk_{b}"), chunk);
    nameNode.Add((b, targets));
    Console.WriteLine($"ბლოკი {b} ({chunk.Length} ბაიტი) → {string.Join(", ", targets)}");
}

// ავარია: node2 "გაითიშა"
Directory.Delete("node2", true);
Console.WriteLine("\n!!! node2 გაითიშა\n");

// წაკითხვა: თითო ბლოკს ვიღებთ პირველი ცოცხალი ასლიდან
using var result = new MemoryStream();
foreach (var (block, replicas) in nameNode)
{
    string? alive = replicas.FirstOrDefault(n => File.Exists(Path.Combine(n, $"blk_{block}")));
    if (alive == null) { Console.WriteLine($"ბლოკი {block} დაიკარგა!"); return; }
    result.Write(File.ReadAllBytes(Path.Combine(alive, $"blk_{block}")));
    Console.WriteLine($"ბლოკი {block} წაკითხულია {alive}-დან");
}

bool same = result.ToArray().AsSpan().SequenceEqual(original);
Console.WriteLine($"\nფაილი აღდგა უცვლელად: {same}");
