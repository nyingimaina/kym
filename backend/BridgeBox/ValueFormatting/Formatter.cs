using System.Globalization;
using BridgeBox;

namespace KYM.BridgeBox.ValueFormatting
{
    public class Formatter
    {
        public string? GetFormattedValue(PropertyMapping propertyMapping, string? sourceValue)
        {
            if (propertyMapping.Formatting == null || string.IsNullOrEmpty(sourceValue))
            {
                return sourceValue;
            }

            var supportedFormattingTypes = string.Join("\n", FormattingType.SupportedFormattingTypes);



            var formattedValue = propertyMapping.Formatting.Type switch
            {
                FormattingType.DateTime => DateTime.ParseExact(sourceValue, propertyMapping.Formatting.Original, CultureInfo.InvariantCulture).ToString(propertyMapping.Formatting.Target),
                _ => throw new Exception($"Formatting type {propertyMapping.Formatting.Type} is not supported. Supported types: {supportedFormattingTypes}")
            };
            
            return new FormattingVariables().GetWithVariableReplaced(formattedValue);

        }

    }
}