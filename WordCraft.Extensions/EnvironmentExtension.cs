using WordCraft.Constants.Enums;

namespace WordCraft.Extensions;

public static class EnvironmentExtension
{
    public static EnvironmentNames MapEnvironmentNameToEnum(string environmentName)
    {
        return environmentName switch
        {
            "Local" => EnvironmentNames.Local,
            "Dev" => EnvironmentNames.Dev,
            "Development" => EnvironmentNames.Dev,
            "Stage" => EnvironmentNames.Stage,
            "Prod" => EnvironmentNames.Prod,
            _ => throw new ArgumentException("Unknown environment")
        };
    }
}
