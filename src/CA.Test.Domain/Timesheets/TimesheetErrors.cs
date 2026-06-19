using CA.Test.Domain.Abstractions;

namespace CA.Test.Domain.Timesheets;

public static class TimssheetErrors
{
    public static Error TimesheetNotFound = new("Timesheet.NotFound", "Timesheet not found");
    public static Error TimesheetNotFoundByUserId = new("Timesheet.NotFoundByUser", "No Timesheet found for this user");
}