// 06 — ნამდვილი IPFS: ფაილის დამატება და წაკითხვა ლოკალური Kubo კვანძის HTTP API-ით
// წინაპირობა: გაშვებული IPFS Desktop ან `ipfs daemon` (API: http://127.0.0.1:5001)
using System.Text;
using System.Text.Json;
Console.OutputEncoding = Encoding.UTF8;

using var http = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5001/api/v0/") };

// 1) ფაილის დამატება (Kubo API ყველა ბრძანებას POST-ით იღებს)
using var form = new MultipartFormDataContent();
form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("გამარჯობა IPFS-იდან!")), "file", "hello.txt");
var addResponse = await http.PostAsync("add", form);
addResponse.EnsureSuccessStatusCode();

using var json = JsonDocument.Parse(await addResponse.Content.ReadAsStringAsync());
string cid = json.RootElement.GetProperty("Hash").GetString()!;
Console.WriteLine($"CID: {cid}");

// 2) წაკითხვა CID-ით — არა "სად დევს", არამედ "რა არის"
var catResponse = await http.PostAsync($"cat?arg={cid}", null);
Console.WriteLine($"შიგთავსი: {await catResponse.Content.ReadAsStringAsync()}");

// 3) იგივე ფაილი საჯარო გეითვეიდან (თუ კვანძი ქსელშია)
Console.WriteLine($"ბრაუზერში: https://ipfs.io/ipfs/{cid}");
