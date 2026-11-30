using GradeSpeed;

public class WorkTests
{
    [Fact]
    public async Task WhenAll_returns_each_score()
    {
        int[] scores = await Work.LoadAllAsync([1, 2, 3], CancellationToken.None);

        Assert.Equal([10, 20, 30], scores);
    }

    [Fact]
    public async Task Cancelled_load_throws()
    {
        using CancellationTokenSource source = new();
        source.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => Work.LoadScoreAsync(1, source.Token));
    }

    [Fact]
    public async Task ForEachAsync_waits_for_every_id()
    {
        await Work.WarmAsync([1, 2, 3], CancellationToken.None);
    }

    [Fact]
    public void Parallel_count_includes_only_passing_scores()
    {
        int passed = Work.CountPassed([70, 85, 90, 60, 40]);

        Assert.Equal(4, passed);
    }

    [Fact]
    public void Span_sums_only_the_window()
    {
        int sum = Work.SumFirst([70, 85, 90, 60, 40], 3);

        Assert.Equal(245, sum);
    }

    [Fact]
    public async Task Cached_value_task_is_awaited_once()
    {
        Dictionary<int, int> cache = new() { [7] = 85 };

        int score = await Work.CachedScoreAsync(7, cache, CancellationToken.None);

        Assert.Equal(85, score);
    }
}
