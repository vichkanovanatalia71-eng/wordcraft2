using System.ComponentModel;

namespace WordCraft.Constants.Enums;

public enum Plans
{
    [Description("Для ФОП")]
    Fop = 1,
    [Description("Для юридичних осіб")]
    UrPerson = 2,
    [Description("Для мереж")]
    Networks = 3,
    [Description("Підписка")]
    Subscription = 4,
    [Description("Переклад подій/заходів")]
    Translation = 5
}