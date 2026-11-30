using GradeSpeed;

int[] ids = [1, 2, 3];
int[] loaded = await Work.LoadAllAsync(ids, CancellationToken.None);
Console.WriteLine(string.Join(", ", loaded));

int[] room = [70, 85, 90, 60, 40];
Console.WriteLine(Work.CountPassed(room));
Console.WriteLine(Work.SumFirst(room, 3));

Dictionary<int, int> cache = new() { [7] = 85 };
int cached = await Work.CachedScoreAsync(7, cache, CancellationToken.None);
Console.WriteLine(cached);
