namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Top-level audit event categories. The category must match the prefix of an
/// <see cref="AuditEventType"/> value (for example <c>Authentication.LoginSucceeded</c>).
/// </summary>
public enum AuditEventCategory
{
    Authentication = 1,
    User = 2,
    Security = 3,
    Navigation = 4,
    Visit = 5,
    DoctorRequest = 6,
    WeeklyPlan = 7,
    Expense = 8,
    Contact = 9,
    Product = 10,
    System = 11,
}
