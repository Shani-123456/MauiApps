namespace ViewModels;

/// <summary>
/// ViewModel למסך אודות האפליקציה (About)
/// </summary>
public class AboutViewModel : BaseViewModel
{
    public string AppName => "MyRestaurant";
    public string VersionText => "גרסה 1.0 (פרויקט גמר מדמ\"ח 5 יח\"ל - שני ששון)";

    public string Description =>
        "אפליקציית MyRestaurant עוזרת למשתמשים למצוא את המסעדות הטובות ביותר עבורם בארץ ובחו\"ל על סמך דירוגים אמיתיים " +
        "בשלוש קטגוריות עיקריות: איכות האוכל, איכות השירות ורמת המחירים (בסולם 1 עד 10).";

    public string ScaleExplanation =>
        "סולם הדירוג (1 עד 10 לכל קטגוריה):\n" +
        "• אוכל: 1 = אוכל לא טוב, 10 = אוכל מעולה\n" +
        "• שירות: 1 = שירות רע, 10 = שירות מצוין\n" +
        "• מחיר: 1 = יקר מאוד, 10 = משתלם ונגיש מאוד";

    public string AlgorithmExplanation =>
        "אלגוריתם ההמלצות מציג עד 10 מסעדות מהכי מדורגת בהכל להכי פחות מדורגת, " +
        "ומאפשר לבחור העדפות סינון (קטגוריה אחת, שתיים, שלוש או ללא העדפות) ומיקום מועדף.";

    public AboutViewModel()
    {
        Title = "אודות";
    }
}
