// 01 — ფაილური სისტემის საფუძვლები: ფაილი, საქაღალდე, სტრიმი
Console.OutputEncoding = System.Text.Encoding.UTF8;   // ქართული ტექსტი Windows ტერმინალშიც გამოჩნდეს

string dir = Path.Combine(Environment.CurrentDirectory, "demo");
Directory.CreateDirectory(dir);

string path = Path.Combine(dir, "students.txt");
File.WriteAllLines(path, ["ანა,92", "გიორგი,85", "ნინო,79"]);

foreach (string line in File.ReadLines(path))   // ხაზ-ხაზ, მთელი ფაილი მეხსიერებაში არ იტვირთება
    Console.WriteLine(line);

var info = new FileInfo(path);
Console.WriteLine($"ზომა: {info.Length} ბაიტი, შეიქმნა: {info.CreationTime}");

// სტრიმი: ფაილს ვკითხულობთ ნაწილ-ნაწილ (ბუფერით)
using FileStream fs = File.OpenRead(path);
byte[] buffer = new byte[16];
int read, total = 0;
while ((read = fs.Read(buffer, 0, buffer.Length)) > 0)
    total += read;
Console.WriteLine($"სტრიმით წაკითხულია {total} ბაიტი");

foreach (string f in Directory.EnumerateFiles(dir))
    Console.WriteLine($"საქაღალდეში: {Path.GetFileName(f)}");
