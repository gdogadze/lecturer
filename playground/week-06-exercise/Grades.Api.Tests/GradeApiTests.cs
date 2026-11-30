using Grades.Api;

public class GradeApiTests
{
    [Theory]
    [InlineData(50, "fail")]
    [InlineData(51, "pass")]
    [InlineData(85, "pass")]
    public void Result_uses_the_pass_line(int score, string expected)
    {
        Assert.Equal(expected, GradeApi.Result(score));
    }
}
