namespace Grades.Api;

public static class GradeApi
{
    public static string Result(int score) => score >= 51 ? "pass" : "fail";
}

public sealed record GradeView(int Score, string Result);
