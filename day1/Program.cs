// ------------------DAY 1----------------------------------

// PART 1
string[] lines = await File.ReadAllLinesAsync("input.txt");

int sum = 1;

Dictionary<int, int> map = [];

for (int i = 0; i < lines.Length; i++)
{
    if (map.ContainsKey(int.Parse(lines[i])))
    {
        map[int.Parse(lines[i])]++;
    }
    else
    {
        map[int.Parse(lines[i])] = 0;
    }
}

map = map.OrderByDescending(kvp => kvp.Value).Take(3).ToDictionary();

foreach (var item in map)
{
    sum *= item.Key;
}

Console.WriteLine("Result: " + sum);

// PART 2
// string[] lines = await File.ReadAllLinesAsync("input.txt");

// int sum = 1;

// Dictionary<int, int> map = [];

// for (int i = 0; i < lines.Length; i++)
// {
//     if (map.ContainsKey(int.Parse(lines[i])))
//     {
//         map[int.Parse(lines[i])]++;
//     }
//     else
//     {
//         map[int.Parse(lines[i])] = 0;
//     }
// }

// map = map.OrderBy(kvp => kvp.Value).Take(3).ToDictionary();

// foreach (var item in map)
// {
//     sum *= item.Key;
// }

// // Console.WriteLine("Result: " + sum);

