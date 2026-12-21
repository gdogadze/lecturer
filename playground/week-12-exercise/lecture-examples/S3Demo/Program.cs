// 08 — AWS S3: bucket, ატვირთვა, სია, ჩამოტვირთვა
// მომზადება: dotnet new console -o S3Demo && cd S3Demo && dotnet add package AWSSDK.S3
// Floci (S3 ემულატორი): docker run -d -p 4566:4566 floci/floci:latest
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var config = new AmazonS3Config
{
    ServiceURL = "http://localhost:4566",   // ლოკალური ემულატორი; ნამდვილ AWS-ზე ამის ნაცვლად: RegionEndpoint = Amazon.RegionEndpoint.EUCentral1
    ForcePathStyle = true,                  // მისამართი: http://host/bucket/key
    AuthenticationRegion = "us-east-1",
    // AWSSDK v4 ნაგულისხმევად ამატებს checksum-ებს, რომლებსაც ზოგი ემულატორი ვერ იგებს
    RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
    ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
};
using var s3 = new AmazonS3Client(new BasicAWSCredentials("test", "test"), config);

const string bucket = "lecture";
await s3.PutBucketAsync(bucket);

await s3.PutObjectAsync(new PutObjectRequest
{
    BucketName = bucket,
    Key = "notes/hello.txt",
    ContentBody = "გამარჯობა, S3!"
});

ListObjectsV2Response list = await s3.ListObjectsV2Async(new ListObjectsV2Request { BucketName = bucket });
foreach (S3Object obj in list.S3Objects ?? [])   // v4-ში ცარიელი სია null-ია
    Console.WriteLine($"{obj.Key}  ({obj.Size} ბაიტი)");

using GetObjectResponse response = await s3.GetObjectAsync(bucket, "notes/hello.txt");
using var reader = new StreamReader(response.ResponseStream);
Console.WriteLine($"შიგთავსი: {await reader.ReadToEndAsync()}");
