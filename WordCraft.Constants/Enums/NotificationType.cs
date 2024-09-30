using System.ComponentModel;

namespace WordCraft.Constants.Enums;

public enum NotificationType
{
    [Description("Акція")]
    Sale = 1,
    [Description("Реклама")]
    Advertising = 2,
    [Description("Пропозиція")]
    Subscription = 3,
    [Description("Привітання")]
    Offer = 4,
}
