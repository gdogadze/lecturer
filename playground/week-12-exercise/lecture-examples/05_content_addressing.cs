// 05 — IPFS-ის მთავარი იდეა: ფაილის მისამართი = მისი შიგთავსის ჰეში
using System.Security.Cryptography;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

string Address(string text) =>
    Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

Console.WriteLine(Address("გამარჯობა, სტუდენტებო!"));
Console.WriteLine(Address("გამარჯობა, სტუდენტებო!"));   // იგივე შიგთავსი → იგივე მისამართი
Console.WriteLine(Address("გამარჯობა, სტუდენტებო?"));   // ერთი სიმბოლო შეიცვალა → სრულიად სხვა მისამართი

// პატარა "კონტენტ-საცავი": ფაილს ვინახავთ მისი ჰეშის სახელით
Directory.CreateDirectory("store");
string Put(string text)
{
    string cid = Address(text);
    string path = Path.Combine("store", cid);
    if (File.Exists(path)) Console.WriteLine($"  უკვე არსებობს, აღარ ვინახავთ (დედუპლიკაცია): {cid[..12]}…");
    else File.WriteAllText(path, text);
    return cid;
}
string Get(string cid)
{
    string text = File.ReadAllText(Path.Combine("store", cid));
    if (Address(text) != cid) throw new Exception("შიგთავსი შეცვლილია!");   // მთლიანობის შემოწმება
    return text;
}

string id1 = Put("ლექცია #5: ფაილური სისტემები");
string id2 = Put("ლექცია #5: ფაილური სისტემები");   // დუბლიკატი
Console.WriteLine($"id1 == id2: {id1 == id2}");
Console.WriteLine($"Get: {Get(id1)}");
