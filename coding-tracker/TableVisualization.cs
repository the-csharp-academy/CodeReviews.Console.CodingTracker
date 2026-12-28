using Spectre.Console;

namespace CodingTracker
{
    internal class TableVisualization
    {
        internal static void ShowTable(List<Coding> tableData)
        {
            var table = new Table()
                .Title("Coding")
                .AddColumn("Id")
                .AddColumn("Date")
                .AddColumn("Duration");

            foreach (var coding in tableData)
            {
                table.AddRow(coding.Id.ToString(), coding.Date, coding.Duration);
            }

            AnsiConsole.Write(table);
        }
    }
}