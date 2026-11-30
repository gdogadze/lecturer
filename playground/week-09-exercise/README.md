# Week 9 exercise — GradeData

Reference solution for the [data lecture](https://github.com/gdogadze/lecturer/blob/main/course/lessons/0007-data.html).

```bash
cd playground/week-09-exercise
dotnet test --configuration Release
dotnet run --project GradeData --configuration Release
```

The program prints `90`. Packages are pinned to EF Core Sqlite 10.0.15 and Dapper 2.1.100 because 11.0.0 does not support `net10.0`. Checked 23 November 2026.
