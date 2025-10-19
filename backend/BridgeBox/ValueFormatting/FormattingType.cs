using System.Reflection;

namespace KYM.BridgeBox.ValueFormatting
{
    internal class FormattingType
    {
        internal const string DateTime = "DateTime";

        static internal HashSet<string> SupportedFormattingTypes
        {
            get
            {
                var typeOfContainer = typeof(FormattingType);

                var constants = typeOfContainer.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                    .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                    .Select(f => (string)f.GetValue(null)!);

                return new HashSet<string>(constants);
            }
        }
    }
}