const string testInputFullPath = @"C:\Users\Peter\RiderProjects\AdventOfCode2026\AdventOfCode\TestInputs";

foreach (FileInfo file in new DirectoryInfo(testInputFullPath).GetFiles())
{
    file.CopyTo(Path.Combine(Directory.GetCurrentDirectory(), "TestInputs", file.Name), true);
}

switch (args.Length)
{
    case 0:
        await Solver.SolveLast(opt => opt.ClearConsole = false);
        break;
    case 1 when args[0].Contains("all", StringComparison.CurrentCultureIgnoreCase):
        await Solver.SolveAll(opt =>
        {
            opt.ShowConstructorElapsedTime = true;
            opt.ShowTotalElapsedTimePerDay = true;
        });
        break;
    default:
    {
        IEnumerable<uint> indices = args.Select(arg => uint.TryParse(arg, out uint index) ? index : uint.MaxValue);

        await Solver.Solve(indices.Where(i => i < uint.MaxValue));
        break;
    }
}
