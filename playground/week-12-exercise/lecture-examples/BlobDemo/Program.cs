// 07 — Azure Blob Storage: კონტეინერი, ატვირთვა, სია, ჩამოტვირთვა
// მომზადება: dotnet new console -o BlobDemo && cd BlobDemo && dotnet add package Azure.Storage.Blobs
// Azurite: docker run -p 10000:10000 mcr.microsoft.com/azure-storage/azurite azurite-blob --blobHost 0.0.0.0 --skipApiVersionCheck
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Azurite-ის სტანდარტული კავშირის სტრიქონი; ნამდვილ Azure-ზე აქ Storage account-ის connection string იწერება
var service = new BlobServiceClient("UseDevelopmentStorage=true");

BlobContainerClient container = service.GetBlobContainerClient("lecture");
await container.CreateIfNotExistsAsync();

// ატვირთვა: "საქაღალდე" სახელშივეა — notes/hello.txt
BlobClient blob = container.GetBlobClient("notes/hello.txt");
await blob.UploadAsync(BinaryData.FromString("გამარჯობა, Blob!"), overwrite: true);

// ლოკალური ფაილის ატვირთვა
File.WriteAllText("local.txt", "ეს ფაილი დისკიდან ავიტვირთეთ");
await container.GetBlobClient("notes/local.txt").UploadAsync("local.txt", overwrite: true);

// სია
await foreach (BlobItem item in container.GetBlobsAsync())
    Console.WriteLine($"{item.Name}  ({item.Properties.ContentLength} ბაიტი)");

// ჩამოტვირთვა
BlobDownloadResult result = await blob.DownloadContentAsync();
Console.WriteLine($"შიგთავსი: {result.Content}");
