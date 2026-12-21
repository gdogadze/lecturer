using GradeFiles;

string path = Path.Combine(AppContext.BaseDirectory, "grades.txt");
Console.WriteLine(await Lab.CountPassedAsync(path));
