using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Composition_App
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            if (member == null) return value.ToString();

            var attr = member.GetCustomAttribute<DisplayAttribute>();
            return attr?.GetName() ?? value.ToString();
        }
    }
}
