using System;
using System.Globalization;
using Microsoft.Data.Sqlite;
namespace CodingTracker;
public class Coding
{
    public int Id { get; set; }
    public string Date { get; set; }
    public string Duration { get; set; }
}