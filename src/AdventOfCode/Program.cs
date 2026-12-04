var solutions = new Solutions();

//var day = new Day(2026, 4);
//var day = Day.Today;
var day = solutions.LatestSolutionDay;
await solutions.VerifyExamples(day);
await solutions.Solve(day);
await solutions.Verify(day);

//await solutions.Verify(day);
//await solutions.VerifyAll();

Console.WriteLine("Done.");
Console.ReadLine();
