namespace CampusLink.Domain;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string ITStaff = "ITStaff";
    public const string Faculty = "Faculty";
    public const string Student = "Student";

    public static readonly IReadOnlyList<string> All = [Admin, ITStaff, Faculty, Student];
}
