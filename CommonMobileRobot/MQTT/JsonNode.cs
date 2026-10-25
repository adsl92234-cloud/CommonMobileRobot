using System.Collections.Generic;

namespace AML
{
    public enum JsonValueType
    {
        String,
        Integer,
        Float,
        Boolean,
        Object,
        Array,
        Null
    }

    public class JsonNode
    {
        public string Key { get; set; } = "";
        public JsonValueType ValueType { get; set; } = JsonValueType.String;
        public string Value { get; set; } = "";
        public List<JsonNode> Children { get; set; } = new List<JsonNode>();

        public string GetDisplayText()
        {
            string icon;
            switch (ValueType)
            {
                case JsonValueType.Object: icon = "📁"; break;
                case JsonValueType.Array: icon = "📋"; break;
                case JsonValueType.Integer:
                case JsonValueType.Float: icon = "🔢"; break;
                case JsonValueType.Boolean: icon = "✅"; break;
                case JsonValueType.Null: icon = "⭕"; break;
                default: icon = "📝"; break;
            }

            switch (ValueType)
            {
                case JsonValueType.Object:
                    return $"{icon} {Key} {{object}}";
                case JsonValueType.Array:
                    return $"{icon} {Key} [array: {Children.Count}]";
                default:
                    string displayVal = Value;
                    if (displayVal != null && displayVal.Length > 30)
                        displayVal = displayVal.Substring(0, 30) + "...";
                    string typeTag = $"<{ValueType.ToString().ToLower()}>";
                    return $"{icon} {Key}: {displayVal}  {typeTag}";
            }
        }
    }
}