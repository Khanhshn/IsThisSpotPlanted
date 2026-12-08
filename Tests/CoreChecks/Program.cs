using System;
using System.IO;
using System.Text.Json;
using GardenPuzzle.Core;
using GardenPuzzle.Validation;

var data=JsonSerializer.Deserialize<LevelCatalog>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Levels.json")),
    new JsonSerializerOptions{IncludeFields=true});
if(args.Length>0&&args[0]=="--solutions")
{
    data.Validate();
    foreach(var level in data.levels)
    {
        int count=GardenSolver.CountSolutions(level,out var solution);
        Console.WriteLine(JsonSerializer.Serialize(new{level.id,count,solution},new JsonSerializerOptions{IncludeFields=true}));
    }
    return;
}
var checks=DomainChecks.Run(data);
Console.WriteLine(JsonSerializer.Serialize(new{passed=checks.Count,failed=0,checks},new JsonSerializerOptions{WriteIndented=true}));
