using GradeData;

public class LabTests
{
    [Fact]
    public async Task Untracked_edit_does_not_replace_the_saved_score()
    {
        string path = Path.Combine(Path.GetTempPath(), $"grades-{Guid.NewGuid():N}.db");

        try
        {
            int score = await Lab.RunAsync(path);
            Assert.Equal(90, score);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
