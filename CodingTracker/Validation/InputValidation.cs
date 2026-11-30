using CodingTracker.Controllers;
using CodingTracker.Exceptions;
using Spectre.Console;

namespace CodingTracker.Validation;

public static class InputValidation
{
    private static readonly CodingSessionController s_codingSessionController = new();
    public static ValidationResult ValidateDateInCurrentYear(this DateTime date)
    {
        var now = DateTime.Now;
        if (date.Year != now.Year)
            return ValidationResult.Error("[red]Date must be in the current year![/]");
        
        return ValidationResult.Success();
    }

    public static ValidationResult ValidateId(this int id)
    {
        try
        {
            s_codingSessionController.Read(id);
        }
        catch (NotFoundException ex)
        {
            return ValidationResult.Error($"[red]{ex.Message}[/]");
        }
        
        return ValidationResult.Success();
    }

    public static ValidationResult ValidateEndDateGreaterThanStartDate(this DateTime date, DateTime startDate)
    {
        return date > startDate ? ValidationResult.Success() : ValidationResult.Error("[red]End date must be greater than start date![red]");
    }
}