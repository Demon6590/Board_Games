using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Text.Json;

namespace WebApplication5;

public class BoardGame
{
    [property: Required]
    public Guid Id { get; init; } = Guid.CreateVersion7();
    [property: Required]
    public string NameGame {get; init;}
    [property: Required]
    public string Publisher{get; init;}
    [property: Required]
    public string YearOfManufacture{get; init;}

    public bool ItDeleted { get; set; } = false;
    
    public static List<BoardGame>? ReadFromFile(string path)
    {
        var json = File.ReadAllText(path);
        var result = JsonSerializer.Deserialize<List<BoardGame>>(json);
        
        return result;
    }
}