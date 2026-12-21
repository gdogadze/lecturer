using GradeFiles;

public class LabTests
{
    [Fact]
    public async Task Pipeline_counts_scores_of_51_and_above()
    {
        string path = Path.Combine(Path.GetTempPath(), $"grades-{Guid.NewGuid():N}.txt");
        await File.WriteAllTextAsync(path, "ნინო 85\nგიორგი 40\nანა 51\n");

        try
        {
            int passed = await Lab.CountPassedAsync(path);
            Assert.Equal(2, passed);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public async Task Last_line_without_newline_still_counts()
    {
        string path = Path.Combine(Path.GetTempPath(), $"grades-{Guid.NewGuid():N}.txt");
        await File.WriteAllTextAsync(path, "ნინო 85\nგიორგი 40\nანა 51");

        try
        {
            int passed = await Lab.CountPassedAsync(path);
            Assert.Equal(2, passed);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
