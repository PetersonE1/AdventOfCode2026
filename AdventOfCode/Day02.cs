namespace AdventOfCode;

public sealed class Day02 : TestableDay
{
    private readonly string _input;
    private readonly Dictionary<char, int> _colorToId = new Dictionary<char, int>
    {
        ['r'] = 0,
        ['o'] = 1,
        ['y'] = 2,
        ['g'] = 3,
        ['b'] = 4,
        ['v'] = 5,
    };

    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        int totalDistance = 0;
        int cachedId = 0;
        foreach (int targetId in _input.Select(c => _colorToId[c]))
        {
            totalDistance += targetId - cachedId + (targetId <= cachedId ? 6 : 0);
            cachedId = targetId;
        }
        return new ValueTask<string>(totalDistance.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        int totalDistance = 0;
        totalDistance += _input.Count(c => c == 'r') * 6;
        totalDistance += _input.Count(c => c == 'v') * 6;
        totalDistance += _input.Count(c => c == 'b') * 6;
        totalDistance += _input.Count(c => c == 'g') * 6;
        totalDistance += _input.Count(c => c == 'y') * 6;
        totalDistance += _input.Count(c => c == 'o') * 6;
        totalDistance -= 5; // Assumes at least one 'o' present
        return new ValueTask<string>(totalDistance.ToString());
    }
}