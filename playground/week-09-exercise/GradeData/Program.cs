using GradeData;

const string path = "grades.db";
if (File.Exists(path)) File.Delete(path);

int score = await Lab.RunAsync(path);
Console.WriteLine(score);
