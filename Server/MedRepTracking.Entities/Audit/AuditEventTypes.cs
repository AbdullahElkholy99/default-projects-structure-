namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Central, extensible taxonomy of audit event names. Producers reference these definitions
/// instead of writing raw strings. Adding an event requires a definition here first.
/// </summary>
public static class AuditEventTypes
{
    public static class Authentication
    {
        public static readonly AuditEventType LoginSucceeded = new("Authentication.LoginSucceeded");
        public static readonly AuditEventType LoginFailed = new("Authentication.LoginFailed");
        public static readonly AuditEventType Logout = new("Authentication.Logout");
        public static readonly AuditEventType TokenRefreshed = new("Authentication.TokenRefreshed");
        public static readonly AuditEventType SessionExpired = new("Authentication.SessionExpired");
        public static readonly AuditEventType SessionRevoked = new("Authentication.SessionRevoked");
        public static readonly AuditEventType MfaEnabled = new("Authentication.MfaEnabled");
        public static readonly AuditEventType MfaDisabled = new("Authentication.MfaDisabled");
    }

    public static class User
    {
        public static readonly AuditEventType Created = new("User.Created");
        public static readonly AuditEventType Updated = new("User.Updated");
        public static readonly AuditEventType Disabled = new("User.Disabled");
        public static readonly AuditEventType Enabled = new("User.Enabled");
        public static readonly AuditEventType RoleChanged = new("User.RoleChanged");
    }

    public static class Security
    {
        public static readonly AuditEventType AccessDenied = new("Security.AccessDenied");
        public static readonly AuditEventType PermissionDenied = new("Security.PermissionDenied");
        public static readonly AuditEventType InvalidAuthentication = new("Security.InvalidAuthentication");
        public static readonly AuditEventType SuspiciousLogin = new("Security.SuspiciousLogin");
    }

    public static class Navigation
    {
        }

    public static class Visit
    {
        public static readonly AuditEventType Created = new("Visit.Created");
        public static readonly AuditEventType Updated = new("Visit.Updated");
        public static readonly AuditEventType Deleted = new("Visit.Deleted");
    }

    public static class DoctorRequest
    {
        public static readonly AuditEventType Submitted = new("DoctorRequest.Submitted");
        public static readonly AuditEventType Approved = new("DoctorRequest.Approved");
        public static readonly AuditEventType Rejected = new("DoctorRequest.Rejected");
    }

    public static class WeeklyPlan
    {
        public static readonly AuditEventType Created = new("WeeklyPlan.Created");
        public static readonly AuditEventType Updated = new("WeeklyPlan.Updated");
        public static readonly AuditEventType Submitted = new("WeeklyPlan.Submitted");
        public static readonly AuditEventType Approved = new("WeeklyPlan.Approved");
        public static readonly AuditEventType Rejected = new("WeeklyPlan.Rejected");
        public static readonly AuditEventType ChangesRequested = new("WeeklyPlan.ChangesRequested");
    }

    public static class Expense
    {
        public static readonly AuditEventType Created = new("Expense.Created");
        public static readonly AuditEventType Updated = new("Expense.Updated");
        public static readonly AuditEventType Submitted = new("Expense.Submitted");
        public static readonly AuditEventType Resubmitted = new("Expense.Resubmitted");
        public static readonly AuditEventType Approved = new("Expense.Approved");
        public static readonly AuditEventType Rejected = new("Expense.Rejected");
        public static readonly AuditEventType Withdrawn = new("Expense.Withdrawn");
        public static readonly AuditEventType Deleted = new("Expense.Deleted");
    }

    public static class Contact
    {
        public static readonly AuditEventType Created = new("Contact.Created");
        public static readonly AuditEventType Updated = new("Contact.Updated");
        public static readonly AuditEventType Assigned = new("Contact.Assigned");
        public static readonly AuditEventType Approved = new("Contact.Approved");
        public static readonly AuditEventType Rejected = new("Contact.Rejected");
    }

    public static class Product
    {
        public static readonly AuditEventType Created = new("Product.Created");
        public static readonly AuditEventType Updated = new("Product.Updated");
        public static readonly AuditEventType Deleted = new("Product.Deleted");
    }

    public static class System
    {
        public static readonly AuditEventType BackgroundJobStarted = new("System.BackgroundJobStarted");
        public static readonly AuditEventType BackgroundJobFailed = new("System.BackgroundJobFailed");
        public static readonly AuditEventType ConfigurationChanged = new("System.ConfigurationChanged");
    }

    private static readonly AuditEventType[] AllEvents = typeof(AuditEventTypes)
        .GetNestedTypes(global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.Static)
        .SelectMany(type => type
            .GetFields(global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.Static)
            .Where(field => field.FieldType == typeof(AuditEventType))
            .Select(field => (AuditEventType)field.GetValue(null)!))
        .ToArray();

    /// <summary>All taxonomy definitions, used by validation and tests.</summary>
    public static IReadOnlyList<AuditEventType> All => AllEvents;

    /// <summary>True when the event type is one of the centrally defined taxonomy entries.</summary>
    public static bool IsDefined(AuditEventType eventType) =>
        AllEvents.Any(candidate => candidate.Value == eventType.Value);
}

