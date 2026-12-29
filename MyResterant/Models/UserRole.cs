namespace Models;

/// <summary>
/// שלוש רמות ההרשאה במערכת (מהרמה הנמוכה ביותר לגבוהה ביותר):
/// Guest (0) - אורח
/// Customer (1) - משתמש רשום
/// Admin (2) - מנהל מערכת
/// </summary>
public enum UserRole
{
    Guest = 0,
    Customer = 1,
    Admin = 2
}
