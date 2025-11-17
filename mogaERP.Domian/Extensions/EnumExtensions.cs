using System.Reflection;
using System.Runtime.Serialization;

namespace mogaERP.Domain.Extensions;
public static class EnumExtensions
{
    public static string GetArabicValue(this Enum value)
    {
        var type = value.GetType();
        var member = type.GetMember(value.ToString()).FirstOrDefault();
        var attr = member?.GetCustomAttribute<EnumMemberAttribute>();
        return attr?.Value ?? value.ToString();
    }
}