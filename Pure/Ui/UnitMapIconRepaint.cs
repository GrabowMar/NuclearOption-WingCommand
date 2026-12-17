using System;
using System.Reflection;

namespace WingCommand
{
    internal static class UnitMapIconRepaint
    {
        internal static MethodInfo Resolve(Type iconType)
        {
            // An inherited MapIcon.UpdateColor must not hide the pre-0.34.6 unit repaint.
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.DeclaredOnly |
                BindingFlags.Public | BindingFlags.NonPublic;
            foreach (string name in new[] { "UpdateColor", "UnitMapIcon_UpdateColor" })
            {
                MethodInfo method = iconType.GetMethod(name, flags, null, Type.EmptyTypes, null);
                if (method != null && method.ReturnType == typeof(void) && !method.ContainsGenericParameters)
                    return method;
            }

            throw new MissingMethodException(iconType.FullName,
                "void UpdateColor() or void UnitMapIcon_UpdateColor()");
        }
    }
}
