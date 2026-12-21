using System.Diagnostics;

var watch = Stopwatch.StartNew();

string text = "2026-12-14";
ReadOnlySpan<char> s = text.AsSpan();
int year  = int.Parse(s.Slice(0, 4));
int month = int.Parse(s.Slice(5, 2));
int day   = int.Parse(s.Slice(8, 2));

Console.WriteLine($"{year:0000}-{month:00}-{day:00}");

watch.Stop();
Console.WriteLine($"elapsed: {watch.Elapsed}");


/////
/// 
/// 

a = [1, 2, 3, 4, 5, 6, 7, 8]
b = [10, 20, 30, 40, 50, 60, 70, 80]


for (int i = 0; i < 8; i++)
    result[i] = a[i] + b[i];     // 8 ბიჯი

//SIMD

using System.Numerics;

var va = new Vector<int>(a);     // ერთად იტვირთება 8 რიცხვი
var vb = new Vector<int>(b);
var vr = va + vb;                // ერთი ბრძანება, 8 შეკრება ერთდროულად
vr.CopyTo(result);


// unsafe API

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// byte[]-ის ინტერპრეტაცია int-ებად, კოპირების გარეშე
byte[] raw = GetNetworkPacket();
Span<int> ints = MemoryMarshal.Cast<byte, int>(raw);

// List<T>-ის შიდა მასივზე პირდაპირ წვდომა
List<int> list = GetList();
Span<int> span = CollectionsMarshal.AsSpan(list);

// ინდექსის შემოწმების გარეშე წაკითხვა
ref int first = ref MemoryMarshal.GetReference(span);
int third = Unsafe.Add(ref first, 2);