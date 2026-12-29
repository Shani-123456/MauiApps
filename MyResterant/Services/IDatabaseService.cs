using Models;

namespace Services;

/// <summary>
/// חוזה שירות בסיס הנתונים - מגדיר את כל הפעולות לפי 3 רמות הרשאה (אורח / משתמש רשום / מנהל)
/// </summary>
public interface IDatabaseService
{
    // אתחול מסד הנתונים והטבלאות
    Task InitializeAsync();

    // --- פעולות פתוחות לכל (אורח / משתמש רשום / מנהל) ---
    Task<User?> GetUserAsync(string username);
    Task<bool> RegisterUserAsync(User user);
    Task<User?> ValidateUserAsync(string username, string password);
    Task<bool> DoesUserExistAsync(string username);

    Task<List<Restaurant>> GetAllRestaurantsAsync();
    Task<List<string>> GetDistinctLocationsAsync();
    Task<int> AddRestaurantRatingAsync(
        string name,
        string location,
        int foodScore,
        int serviceScore,
        int priceScore,
        int userId);
    Task<List<Restaurant>> GetTopRecommendedRestaurantsAsync(
        RestaurantFilterCriteria criteria,
        int topCount = 10);

    // --- פעולות למשתמש רשום ומנהל (Customer / Admin) ---
    Task<int> UpdateUserAsync(User user);
    Task<int> SaveSearchHistoryAsync(SearchHistory history);
    Task<List<SearchHistory>> GetSearchHistoryByUserAsync(int userId);
    Task<int> DeleteSearchHistoryAsync(SearchHistory history);

    // --- פעולות למנהל מערכת בלבד (Admin) ---
    Task<List<User>> GetAllUsersAsync();
    Task<bool> AddUserByAdminAsync(User user);
    Task<int> UpdateUserRoleAsync(int userId, string newRole);
    Task<int> SetUserBlockedAsync(int userId, bool isBlocked);
    Task<int> DeleteUserAsync(User user);
    Task<int> DeleteRestaurantAsync(Restaurant restaurant);
}
