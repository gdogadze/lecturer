namespace GradeSpeed;

public static class Work
{
    public static async Task<int> LoadScoreAsync(int id, CancellationToken token)
    {
        await Task.Delay(20, token);
        return id * 10;
    }

    public static async Task<int[]> LoadAllAsync(int[] ids, CancellationToken token)
    {
        Task<int>[] jobs =
        [
            LoadScoreAsync(ids[0], token),
            LoadScoreAsync(ids[1], token),
            LoadScoreAsync(ids[2], token)
        ];
        return await Task.WhenAll(jobs);
    }

    public static async Task WarmAsync(int[] ids, CancellationToken token)
    {
        await Parallel.ForEachAsync(ids, token, async (id, inner) =>
        {
            await LoadScoreAsync(id, inner);
        });
    }

    public static int CountPassed(int[] scores)
    {
        int passed = 0;
        Parallel.ForEach(scores, score =>
        {
            if (score >= 51) Interlocked.Increment(ref passed);
        });
        return passed;
    }

    public static int SumFirst(int[] scores, int count)
    {
        ReadOnlySpan<int> window = scores.AsSpan(0, count);
        int sum = 0;
        foreach (int score in window) sum += score;
        return sum;
    }

    public static ValueTask<int> CachedScoreAsync(
        int id,
        Dictionary<int, int> cache,
        CancellationToken token)
    {
        if (cache.TryGetValue(id, out int score))
            return new ValueTask<int>(score);

        return new ValueTask<int>(LoadScoreAsync(id, token));
    }
}
