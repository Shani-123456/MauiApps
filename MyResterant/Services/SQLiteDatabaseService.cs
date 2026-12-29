using SQLite;
using Models;
using MyResterant;

namespace Services;

/// <summary>
/// מימוש שירות בסיס הנתונים המקומי SQLite הכולל בקרת גישה לפי 3 רמות הרשאה (אורח / רשום / מנהל)
/// </summary>
public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private readonly string _databasePath;
    private readonly SQLiteOpenFlags _flags;

    /// <summary>
    /// בנאי ברירת מחדל המשתמש בקבועי התצורה מתוך Constants
    /// </summary>
    public SQLiteDatabaseService() : this(Constants.DatabasePath, Constants.Flags)
    {
    }

    /// <summary>
    /// בנאי המאפשר הזרקת נתיב מותאם (שימושי גם לבדיקות יחידה)
    /// </summary>
    public SQLiteDatabaseService(string databasePath, SQLiteOpenFlags flags = Constants.Flags)
    {
        _databasePath = databasePath;
        _flags = flags;
    }

    /// <summary>
    /// בקרת גישה בשכבת השירותים: מוודאת שלמשתמש המחובר יש את רמת ההרשאה הנדרשת לפעולה
    /// </summary>
    private static void EnsurePermission(UserRole requiredRole, string actionName)
    {
        if (!AppSession.HasPermission(requiredRole))
        {
            throw new UnauthorizedAccessException(
                $"אין הרשאת גישה לפעולה '{actionName}'. נדרשת הרשאה ברמת {requiredRole}.");
        }
    }

    /// <summary>
    /// אתחול עצל (Lazy Initialization): יצירת החיבור, יצירת הטבלאות וזריעת נתוני פתיחה
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        _connection = new SQLiteAsyncConnection(_databasePath, _flags);

        // יצירת הטבלאות בהתאם למודלים (Code-First)
        await _connection.CreateTableAsync<User>();
        await _connection.CreateTableAsync<Restaurant>();
        await _connection.CreateTableAsync<RestaurantReview>();
        await _connection.CreateTableAsync<SearchHistory>();

        // זריעת נתוני פתיחה אם הטבלאות ריקות
        await SeedInitialDataAsync();
    }

    /// <summary>
    /// זריעת נתוני דוגמה ראשוניים: משתמש מנהל, משתמש רגיל ו-14 מסעדות מדורגות
    /// </summary>
    private async Task SeedInitialDataAsync()
    {
        if (_connection == null) return;

        int userCount = await _connection.Table<User>().CountAsync();
        if (userCount == 0)
        {
            await _connection.InsertAsync(new User
            {
                Username = "admin",
                Password = "123",
                Email = "admin@myresterant.com",
                FullName = "מנהל המערכת",
                Role = "Admin",
                IsBlocked = false,
                CreatedAt = DateTime.Now
            });

            await _connection.InsertAsync(new User
            {
                Username = "demo",
                Password = "123",
                Email = "demo@myresterant.com",
                FullName = "משתמש לדוגמה",
                Role = "Customer",
                IsBlocked = false,
                CreatedAt = DateTime.Now
            });
        }

        int restaurantCount = await _connection.Table<Restaurant>().CountAsync();
        if (restaurantCount == 0)
        {
            var initialRestaurants = new List<(string Name, string Location, int Food, int Service, int Price)>
            {
                ("השולחן הים תיכוני", "תל אביב", 9, 9, 7),
                ("ביסטרו השדרה", "תל אביב", 10, 8, 5),
                ("פיצה נאפולי", "תל אביב", 8, 7, 9),
                ("סושי טוקיו", "תל אביב", 9, 6, 6),
                ("חצר האבן", "ירושלים", 9, 9, 8),
                ("טעמי השוק", "ירושלים", 8, 8, 9),
                ("המטבח של דנה", "ירושלים", 7, 10, 8),
                ("גלים בנמל", "חיפה", 9, 8, 7),
                ("פסטה פרסקה", "חיפה", 8, 9, 9),
                ("גריל הכרמל", "חיפה", 7, 6, 8),
                ("קפה מרינה", "הרצליה", 8, 9, 6),
                ("אסיה פיוז'ן", "הרצליה", 9, 8, 7),
                ("המקום הטוב", "הוד השרון", 9, 9, 9),
                ("בורגר אקספרס", "ראשון לציון", 7, 8, 10)
            };

            foreach (var item in initialRestaurants)
            {
                var restaurant = new Restaurant
                {
                    Name = item.Name,
                    Location = item.Location,
                    FoodRating = item.Food,
                    ServiceRating = item.Service,
                    PriceRating = item.Price,
                    RatingsCount = 1,
                    AddedByUserId = 1,
                    CreatedAt = DateTime.Now
                };

                await _connection.InsertAsync(restaurant);

                await _connection.InsertAsync(new RestaurantReview
                {
                    RestaurantId = restaurant.Id,
                    UserId = 1,
                    FoodScore = item.Food,
                    ServiceScore = item.Service,
                    PriceScore = item.Price,
                    CreatedAt = DateTime.Now
                });
            }
        }
    }

    #region פעולות פתוחות לכל (אורח / רשום / מנהל)

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == username.ToLower())
            .FirstOrDefaultAsync();
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == username.ToLower() && u.Password == password)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        await InitializeAsync();
        int count = await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == username.ToLower())
            .CountAsync();
        return count > 0;
    }

    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();

        bool exists = await DoesUserExistAsync(user.Username);
        if (exists)
            return false;

        // בהרשמה רגילה ע"י אורח תמיד מקבלים תפקיד Customer בלבד (מניעת העלאת הרשאות)
        user.Role = "Customer";
        user.IsBlocked = false;

        int result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    public async Task<List<Restaurant>> GetAllRestaurantsAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<Restaurant>()
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<string>> GetDistinctLocationsAsync()
    {
        await InitializeAsync();
        var allRestaurants = await _connection!.Table<Restaurant>().ToListAsync();

        var locations = new List<string> { "הכל" };
        var uniqueCities = allRestaurants
            .Select(r => r.Location.Trim())
            .Where(loc => !string.IsNullOrWhiteSpace(loc))
            .Distinct()
            .OrderBy(loc => loc)
            .ToList();

        locations.AddRange(uniqueCities);
        return locations;
    }

    public async Task<int> AddRestaurantRatingAsync(
        string name,
        string location,
        int foodScore,
        int serviceScore,
        int priceScore,
        int userId)
    {
        await InitializeAsync();

        string cleanName = name.Trim();
        string cleanLocation = location.Trim();

        var existing = await _connection!.Table<Restaurant>()
            .Where(r => r.Name.ToLower() == cleanName.ToLower()
                     && r.Location.ToLower() == cleanLocation.ToLower())
            .FirstOrDefaultAsync();

        int restaurantId;

        if (existing == null)
        {
            var newRestaurant = new Restaurant
            {
                Name = cleanName,
                Location = cleanLocation,
                FoodRating = foodScore,
                ServiceRating = serviceScore,
                PriceRating = priceScore,
                RatingsCount = 1,
                AddedByUserId = userId,
                CreatedAt = DateTime.Now
            };

            await _connection.InsertAsync(newRestaurant);
            restaurantId = newRestaurant.Id;

            await _connection.InsertAsync(new RestaurantReview
            {
                RestaurantId = restaurantId,
                UserId = userId,
                FoodScore = foodScore,
                ServiceScore = serviceScore,
                PriceScore = priceScore,
                CreatedAt = DateTime.Now
            });

            return restaurantId;
        }
        else
        {
            restaurantId = existing.Id;

            await _connection.InsertAsync(new RestaurantReview
            {
                RestaurantId = restaurantId,
                UserId = userId,
                FoodScore = foodScore,
                ServiceScore = serviceScore,
                PriceScore = priceScore,
                CreatedAt = DateTime.Now
            });

            var allReviews = await _connection.Table<RestaurantReview>()
                .Where(rev => rev.RestaurantId == restaurantId)
                .ToListAsync();

            existing.RatingsCount = allReviews.Count;
            existing.FoodRating = Math.Round(allReviews.Average(rev => rev.FoodScore), 1);
            existing.ServiceRating = Math.Round(allReviews.Average(rev => rev.ServiceScore), 1);
            existing.PriceRating = Math.Round(allReviews.Average(rev => rev.PriceScore), 1);

            await _connection.UpdateAsync(existing);
            return restaurantId;
        }
    }

    public async Task<List<Restaurant>> GetTopRecommendedRestaurantsAsync(
        RestaurantFilterCriteria criteria,
        int topCount = 10)
    {
        await InitializeAsync();

        var allRestaurants = await _connection!.Table<Restaurant>().ToListAsync();
        var filtered = new List<Restaurant>();

        foreach (var restaurant in allRestaurants)
        {
            if (!string.IsNullOrWhiteSpace(criteria.SelectedLocation) &&
                criteria.SelectedLocation != "הכל" &&
                !restaurant.Location.Equals(criteria.SelectedLocation, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (criteria.UseFoodPreference && restaurant.FoodRating < criteria.MinFoodRating)
                continue;

            if (criteria.UseServicePreference && restaurant.ServiceRating < criteria.MinServiceRating)
                continue;

            if (criteria.UsePricePreference && restaurant.PriceRating < criteria.MinPriceRating)
                continue;

            bool hasAnyPreference = criteria.UseFoodPreference ||
                                    criteria.UseServicePreference ||
                                    criteria.UsePricePreference;

            double foodWeight = hasAnyPreference && criteria.UseFoodPreference ? 2.0 : 1.0;
            double serviceWeight = hasAnyPreference && criteria.UseServicePreference ? 2.0 : 1.0;
            double priceWeight = hasAnyPreference && criteria.UsePricePreference ? 2.0 : 1.0;

            double totalWeight = foodWeight + serviceWeight + priceWeight;
            double weightedScore =
                (restaurant.FoodRating * foodWeight +
                 restaurant.ServiceRating * serviceWeight +
                 restaurant.PriceRating * priceWeight) / totalWeight;

            restaurant.MatchScore = Math.Round(weightedScore, 2);
            filtered.Add(restaurant);
        }

        var topList = filtered
            .OrderByDescending(r => r.MatchScore)
            .ThenByDescending(r => r.AverageRating)
            .ThenBy(r => r.Name)
            .Take(topCount)
            .ToList();

        for (int i = 0; i < topList.Count; i++)
        {
            topList[i].RankPosition = i + 1;
        }

        return topList;
    }

    #endregion

    #region פעולות למשתמש רשום ומנהל (Customer / Admin)

    public async Task<int> UpdateUserAsync(User user)
    {
        // בקרת גישה: רק משתמש מחובר יכול לעדכן את פרטיו שלו, או מנהל את כלל המשתמשים
        EnsurePermission(UserRole.Customer, "עדכון פרטי משתמש");

        if (!AppSession.IsAdmin && AppSession.CurrentUser?.Id != user.Id)
            throw new UnauthorizedAccessException("אין הרשאה לעדכן פרטים של משתמש אחר.");

        await InitializeAsync();
        return await _connection!.UpdateAsync(user);
    }

    public async Task<int> SaveSearchHistoryAsync(SearchHistory history)
    {
        EnsurePermission(UserRole.Customer, "שמירת היסטוריית חיפוש");

        if (!AppSession.IsAdmin && AppSession.CurrentUser?.Id != history.UserId)
            throw new UnauthorizedAccessException("אין הרשאה לשמור היסטוריה עבור משתמש אחר.");

        await InitializeAsync();
        return await _connection!.InsertAsync(history);
    }

    public async Task<List<SearchHistory>> GetSearchHistoryByUserAsync(int userId)
    {
        EnsurePermission(UserRole.Customer, "צפייה בהיסטוריית חיפושים");

        if (!AppSession.IsAdmin && AppSession.CurrentUser?.Id != userId)
            throw new UnauthorizedAccessException("אין הרשאה לצפות בהיסטוריה של משתמש אחר.");

        await InitializeAsync();
        return await _connection!.Table<SearchHistory>()
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.SearchedAt)
            .ToListAsync();
    }

    public async Task<int> DeleteSearchHistoryAsync(SearchHistory history)
    {
        EnsurePermission(UserRole.Customer, "מחיקת פריט מהיסטוריית חיפושים");

        if (!AppSession.IsAdmin && AppSession.CurrentUser?.Id != history.UserId)
            throw new UnauthorizedAccessException("אין הרשאה למחוק היסטוריה של משתמש אחר.");

        await InitializeAsync();
        return await _connection!.DeleteAsync(history);
    }

    #endregion

    #region פעולות למנהל מערכת בלבד (Admin Only)

    public async Task<List<User>> GetAllUsersAsync()
    {
        EnsurePermission(UserRole.Admin, "צפייה ברשימת כל המשתמשים");

        await InitializeAsync();
        return await _connection!.Table<User>()
            .OrderBy(u => u.Id)
            .ToListAsync();
    }

    /// <summary>
    /// הוספת משתמש חדש (רגיל או מנהל) ישירות ממסך ניהול המערכת
    /// </summary>
    public async Task<bool> AddUserByAdminAsync(User user)
    {
        EnsurePermission(UserRole.Admin, "הוספת משתמש ע\"י מנהל");

        await InitializeAsync();

        bool exists = await DoesUserExistAsync(user.Username);
        if (exists)
            return false;

        user.Role = user.Role == "Admin" ? "Admin" : "Customer";
        user.CreatedAt = DateTime.Now;

        int result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    /// <summary>
    /// הוספה או הסרה של הרשאת מנהל עבור משתמש רשום
    /// </summary>
    public async Task<int> UpdateUserRoleAsync(int userId, string newRole)
    {
        EnsurePermission(UserRole.Admin, "עדכון הרשאות מנהל למשתמש");

        if (AppSession.CurrentUser?.Id == userId)
            throw new InvalidOperationException("לא ניתן לשנות את הרשאת המנהל המחובר כרגע.");

        await InitializeAsync();

        var user = await _connection!.Table<User>()
            .Where(u => u.Id == userId)
            .FirstOrDefaultAsync();

        if (user == null) return 0;

        user.Role = newRole == "Admin" ? "Admin" : "Customer";
        return await _connection.UpdateAsync(user);
    }

    /// <summary>
    /// חסימה או ביטול חסימה של משתמש רשום ע"י מנהל
    /// </summary>
    public async Task<int> SetUserBlockedAsync(int userId, bool isBlocked)
    {
        EnsurePermission(UserRole.Admin, "חסימה / שחרור משתמש");

        if (AppSession.CurrentUser?.Id == userId)
            throw new InvalidOperationException("לא ניתן לחסום את המנהל המחובר כרגע.");

        await InitializeAsync();

        var user = await _connection!.Table<User>()
            .Where(u => u.Id == userId)
            .FirstOrDefaultAsync();

        if (user == null) return 0;

        user.IsBlocked = isBlocked;
        return await _connection.UpdateAsync(user);
    }

    public async Task<int> DeleteUserAsync(User user)
    {
        EnsurePermission(UserRole.Admin, "מחיקת משתמש");

        if (AppSession.CurrentUser?.Id == user.Id)
            throw new InvalidOperationException("לא ניתן למחוק את המנהל המחובר כרגע.");

        await InitializeAsync();

        // מחיקה מדורגת (Cascade Delete) של היסטוריית החיפושים של המשתמש
        await _connection!.Table<SearchHistory>()
            .Where(h => h.UserId == user.Id)
            .DeleteAsync();

        return await _connection.DeleteAsync(user);
    }

    public async Task<int> DeleteRestaurantAsync(Restaurant restaurant)
    {
        EnsurePermission(UserRole.Admin, "מחיקת מסעדה");

        await InitializeAsync();

        // מחיקה מדורגת (Cascade Delete) של כל הדירוגים השייכים למסעדה
        await _connection!.Table<RestaurantReview>()
            .Where(rev => rev.RestaurantId == restaurant.Id)
            .DeleteAsync();

        return await _connection.DeleteAsync(restaurant);
    }

    #endregion
}
