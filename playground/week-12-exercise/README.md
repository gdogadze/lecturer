# Weeks 12 and 13 exercise — GradeFiles

Reference solution for the [file systems lecture](https://github.com/gdogadze/lecturer/blob/main/course/lessons/0010-files.html).

```bash
cd playground/week-12-exercise
dotnet test --configuration Release
dotnet run --project GradeFiles --configuration Release
```

The program prints `2`. The file has three scores: 85, 40, and 51. The pass line is 51. Azure Blob, AWS S3, DFS, and IPFS stay names in the lecture. The lab does not create a cloud account or start an IPFS node.
