using System.ComponentModel;

namespace WordCraft.Extensions;

public static class EnumExtension
{
    public static string? GetEnumDescription<T>(T value) where T : Enum
    {
        if (!Enum.IsDefined(typeof(T), value))
        {
            return null;
        }

        var enumValue = (T)Enum.ToObject(typeof(T), value);
        var field = enumValue.GetType().GetField(enumValue.ToString());
        var attribute = (DescriptionAttribute)field.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault();

        return attribute?.Description;
    }
    
    public static Dictionary<string, int> GetEnumDescriptions<T>() where T : Enum
    {
        var descriptions = new Dictionary<string, int>();
    
        foreach (T enumValue in Enum.GetValues(typeof(T)))
        {
            var field = enumValue.GetType().GetField(enumValue.ToString());
            var attribute = (DescriptionAttribute)field.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault();
            var description = attribute == null ? enumValue.ToString() : attribute.Description;
            descriptions.Add(description, Convert.ToInt32(enumValue));
        }
    
        return descriptions;
    }

    public static List<byte> GetByteEnumIds<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T)).Cast<byte>().ToList();
    }

    public static List<int> GetIntEnumIds<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T)).Cast<int>().ToList();
    }
}