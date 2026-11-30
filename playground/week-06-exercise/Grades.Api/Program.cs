using Grades.Api;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

app.MapGet("/grades/{score:int}", (int score) => new GradeView(score, GradeApi.Result(score)));

app.Run();
