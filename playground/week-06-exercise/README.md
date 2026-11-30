# Weeks 6 and 7 exercise — Grades.Api

Reference solution for the [cloud lecture](https://github.com/gdogadze/lecturer/blob/main/course/lessons/0006-cloud.html).

```bash
cd playground/week-06-exercise
dotnet test --configuration Release
dotnet run --project Grades.Api
```

`http://localhost:5088/grades/85` returns `pass`. `http://localhost:5088/grades/50` returns `fail`. The Dockerfile and `grades.yaml` are the text the lecture reads. The lab does not require Docker or a cluster.
