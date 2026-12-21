# Weeks 12 and 13 stay on one local grades file

The lab reads `grades.txt` with `PipeReader`, splits lines on `\n`, and prints 2. The file holds 85, 40, and 51. Azure Blob, AWS S3, DFS, and IPFS are named. No cloud account and no IPFS node start in the room.

**Evidence**: The syllabus puts file systems, `System.IO.Pipelines`, Azure Blob, AWS S3, DFS, and IPFS in weeks 12 and 13, with a 2-hour lecture and a 1-hour lab. Weeks 6 and 7 already kept cloud names off the lab machine. On 21 December 2026, `dotnet run` printed 2 and both tests passed on .NET 10. `Azure.Storage.Blobs` 12.30.2 and `AWSSDK.S3` 4.1.100.2 were the current packages that day.

**Implications**: Do not open week 14 by uploading the grades file. Graphics is the next skill. If a later lab needs cloud storage, the local pipeline count is already the floor.
