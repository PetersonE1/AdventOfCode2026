namespace AdventOfCode;

//[RunTest]
public sealed class Day01 : TestableDay
{
    private readonly int[] _ids;
    private readonly int[] _sortedIdsByDescending;

    public Day01()
    {
        string input = File.ReadAllText(InputFilePath);
        _ids = [.. input.Split('\n').Select(int.Parse)];
        
        Dictionary<int, int> countedIds = new();
        foreach (int id in _ids)
        {
            if (!countedIds.TryAdd(id, 1))
                countedIds[id]++;
        }
        _sortedIdsByDescending =
        [
            .. countedIds.OrderByDescending(x => x.Value)
                .ThenBy(x => x.Key)
                .Select(x => x.Key)
        ];
    }

    public override ValueTask<string> Solve_1() => new (
        (_sortedIdsByDescending[0] * _sortedIdsByDescending[1] * _sortedIdsByDescending[2]).ToString());

    public override ValueTask<string> Solve_2() => new (
        (_sortedIdsByDescending[^1] * _sortedIdsByDescending[^2] * _sortedIdsByDescending[^3]).ToString());
}