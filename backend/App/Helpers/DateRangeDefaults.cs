using App.Types;

namespace App.Helpers;

public static class DateRangeDefaults
{
    public static bool TryResolve(
        Option<DateOnly> startDate,
        Option<DateOnly> endDate,
        DateOnly today,
        out DateOnly start,
        out DateOnly end,
        out Dictionary<string, string[]> errors)
    {
        end = endDate.GetValueOrDefault(today);
        start = startDate.GetValueOrDefault(end.AddMonths(-1));
        errors = [];

        if (end == default)
        {
            // Some(invalid date)
            errors["endDate"] = ["End date is invalid."];
        }

        if (start == default)
        {
            // Some(invalid date)
            errors["startDate"] = ["Start date is invalid."];
        }
        else if (start > end)
        {
            errors["startDate"] = ["Start date must be before or on end date."];
            return false;
        }

        return errors.Count == 0;
    }
}
