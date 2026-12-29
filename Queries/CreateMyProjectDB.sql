
-- 1. טבלת משתמשים (Users)
-- שומרת את פרטי המשתמשים, תפקידם (Customer / Admin) וסטטוס חסימה
CREATE TABLE Users (
    Id INTEGER PRIMARY KEY ,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Email TEXT NOT NULL,
    FullName TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Customer',
    IsBlocked INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL
);

-- 2. טבלת מסעדות (Restaurants)
-- שומרת את פרטי המסעדות ואת הדירוגים הממוצעים שלהן (1 עד 10)
-- 1 = מחיר יקר / אוכל לא טוב / שירות רע, 10 = הכי טוב
CREATE TABLE Restaurants (
    Id INTEGER PRIMARY KEY ,
    Name TEXT NOT NULL,
    Location TEXT NOT NULL,
    FoodRating REAL NOT NULL,
    ServiceRating REAL NOT NULL,
    PriceRating REAL NOT NULL,
    RatingsCount INTEGER NOT NULL DEFAULT 1,
    AddedByUserId INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL
);


-- 3. טבלת דירוגי מסעדות (RestaurantReviews)
-- טבלת קשר המכילה כל דירוג שהוזן למסעדה עם מפתח זר לטבלת Restaurants
CREATE TABLE RestaurantReviews (
    Id INTEGER PRIMARY KEY ,
    RestaurantId INTEGER NOT NULL,
    UserId INTEGER NOT NULL DEFAULT 0,
    FoodScore INTEGER NOT NULL,
    ServiceScore INTEGER NOT NULL,
    PriceScore INTEGER NOT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (RestaurantId) REFERENCES Restaurants(Id) ON DELETE CASCADE
);


-- 4. טבלת היסטוריית חיפושים (SearchHistories)
-- שומרת את היסטוריית החיפושים וההעדפות של כל משתמש רשום (עבור HistoryPage)
CREATE TABLE SearchHistories (
    Id INTEGER PRIMARY KEY ,
    UserId INTEGER NOT NULL,
    SelectedLocation TEXT NOT NULL,
    UseFoodPreference INTEGER NOT NULL DEFAULT 0,
    MinFoodRating INTEGER NOT NULL DEFAULT 1,
    UseServicePreference INTEGER NOT NULL DEFAULT 0,
    MinServiceRating INTEGER NOT NULL DEFAULT 1,
    UsePricePreference INTEGER NOT NULL DEFAULT 0,
    MinPriceRating INTEGER NOT NULL DEFAULT 1,
    ResultsCount INTEGER NOT NULL DEFAULT 0,
    SearchedAt TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

