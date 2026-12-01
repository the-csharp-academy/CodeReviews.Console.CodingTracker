using CodingTracker.Controllers;
using CodingTracker.Exceptions;
using Spectre.Console;

namespace CodingTracker.Validation;

public static class InputValidation
{
    private static readonly CodingController SCodingController = new();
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
            SCodingController.Read(id);
        }
        catch (NotFoundException ex)
        {
            return ValidationResult.Error($"[red]{ex.Message}[/]");
        }
        
        return ValidationResult.Success();
    }

    public static ValidationResult ValidateEndDateGreaterThanStartDate(this DateTime date, DateTime startDate)
    {
        return date > startDate ? ValidationResult.Success() : ValidationResult.Error("[red]End date must be greater than start date![/]");
    }

    public static ValidationResult ValidateDaysQuery(this int days)
    {
        return days is < 7 and > 0 ? ValidationResult.Success() : ValidationResult.Error("[red]Days amount must be between 0 and 7![/]");
    }
    
    public static ValidationResult ValidateWeeksQuery(this int weeks)
    {
        return weeks is < 52 and > 0 ? ValidationResult.Success() : ValidationResult.Error("[red]Weeks amount must be between 0 and 52![/]");
    }
}