using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace KYM.BridgeBox.ValueFormatting
{
    public class FormattingVariables
    {
        private readonly ReadOnlyDictionary<string, Func<string>> Variables = new ReadOnlyDictionary<string, Func<string>>(new Dictionary<string, Func<string>>());

        public FormattingVariables()
        {
            Variables = new ReadOnlyDictionary<string, Func<string>>(new Dictionary<string, Func<string>>()
            {
                { "Year", () => DateTime.Now.Year.ToString() }
            });
        }

        private string GetVariableValue(string variableName)
        {
            var cleanedVariableName = variableName.Replace("{{", "").Replace("}}", "");
            if (Variables.TryGetValue(cleanedVariableName, out var variableValueFunc))
            {
                return variableValueFunc.Invoke();
            }
            else
            {
                var supportedVariables = string.Join("\n", Variables.Keys);
                throw new Exception($"Variable {variableName} is not supported. Supported variables: {supportedVariables}\n\nPlease not that the variables are case sensitive.");
            }
        }

        public string GetWithVariableReplaced(string inputString)
        {
            var detectedVariables = Regex.Matches(inputString, @"{{.*?}}").Cast<Match>().Select(match => match.Value).ToList();
            foreach (var detectedVariable in detectedVariables)
            {
                var variableValue = GetVariableValue(detectedVariable);
                inputString = inputString.Replace(detectedVariable, variableValue);
            }
            return inputString;
        }
        
    }
}