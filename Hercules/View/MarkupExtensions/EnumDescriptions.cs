using EnumsNET;
using System;
using System.Linq;
using System.Windows.Markup;

namespace Hercules.Controls
{
    public class EnumDescriptions(Type type) : MarkupExtension
    {
        private record EnumValue(object Value, string? Description)
        {
            public override string? ToString() => Description;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Enums.GetMembers(type).Select(m => new EnumValue(m.Value, m.AsString(EnumFormat.Description, EnumFormat.Name)));
        }
    }
}
