using AML;
using System;
using System.Collections.Generic;
using System.Text;

namespace AML
{
    public static class JsonBuilder
    {
        // ====== 從 JsonNode 樹產生 JSON 字串 ======
        public static string ToJson(List<JsonNode> rootChildren, int indent = 0)
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            BuildObject(sb, rootChildren, indent + 1);
            sb.Append("}");
            return sb.ToString();
        }

        private static void BuildObject(StringBuilder sb, List<JsonNode> nodes, int indent)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                var node = nodes[i];
                string pad = new string(' ', indent * 4);
                string comma = (i < nodes.Count - 1) ? "," : "";

                switch (node.ValueType)
                {
                    case JsonValueType.String:
                        sb.AppendLine($"{pad}\"{node.Key}\": \"{EscapeJson(node.Value)}\"{comma}");
                        break;
                    case JsonValueType.Integer:
                    case JsonValueType.Float:
                        sb.AppendLine($"{pad}\"{node.Key}\": {node.Value}{comma}");
                        break;
                    case JsonValueType.Boolean:
                        sb.AppendLine($"{pad}\"{node.Key}\": {node.Value.ToLower()}{comma}");
                        break;
                    case JsonValueType.Null:
                        sb.AppendLine($"{pad}\"{node.Key}\": null{comma}");
                        break;
                    case JsonValueType.Object:
                        sb.AppendLine($"{pad}\"{node.Key}\": {{");
                        BuildObject(sb, node.Children, indent + 1);
                        sb.AppendLine($"{pad}}}{comma}");
                        break;
                    case JsonValueType.Array:
                        sb.AppendLine($"{pad}\"{node.Key}\": [");
                        BuildArray(sb, node.Children, indent + 1);
                        sb.AppendLine($"{pad}]{comma}");
                        break;
                }
            }
        }

        private static void BuildArray(StringBuilder sb, List<JsonNode> items, int indent)
        {
            string pad = new string(' ', indent * 4);
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                string comma = (i < items.Count - 1) ? "," : "";

                switch (item.ValueType)
                {
                    case JsonValueType.String:
                        sb.AppendLine($"{pad}\"{EscapeJson(item.Value)}\"{comma}");
                        break;
                    case JsonValueType.Integer:
                    case JsonValueType.Float:
                        sb.AppendLine($"{pad}{item.Value}{comma}");
                        break;
                    case JsonValueType.Boolean:
                        sb.AppendLine($"{pad}{item.Value.ToLower()}{comma}");
                        break;
                    case JsonValueType.Null:
                        sb.AppendLine($"{pad}null{comma}");
                        break;
                    case JsonValueType.Object:
                        sb.AppendLine($"{pad}{{");
                        BuildObject(sb, item.Children, indent + 1);
                        sb.AppendLine($"{pad}}}{comma}");
                        break;
                    case JsonValueType.Array:
                        sb.AppendLine($"{pad}[");
                        BuildArray(sb, item.Children, indent + 1);
                        sb.AppendLine($"{pad}]{comma}");
                        break;
                }
            }
        }

        private static string EscapeJson(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"")
                    .Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
        }

        // ====== 從 JSON 字串解析成 JsonNode 樹 ======
        public static List<JsonNode> ParseJson(string json)
        {
            json = json.Trim();
            int pos = 0;
            var token = ParseValue(json, ref pos);
            if (token is Dictionary<string, object> dict)
                return DictToNodes(dict);
            return new List<JsonNode>();
        }

        private static List<JsonNode> DictToNodes(Dictionary<string, object> dict)
        {
            var nodes = new List<JsonNode>();
            foreach (var kv in dict)
            {
                nodes.Add(ObjectToNode(kv.Key, kv.Value));
            }
            return nodes;
        }

        private static JsonNode ObjectToNode(string key, object value)
        {
            var node = new JsonNode { Key = key };

            if (value == null)
            {
                node.ValueType = JsonValueType.Null;
                node.Value = "";
            }
            else if (value is string s)
            {
                node.ValueType = JsonValueType.String;
                node.Value = s;
            }
            else if (value is long || value is int)
            {
                node.ValueType = JsonValueType.Integer;
                node.Value = value.ToString();
            }
            else if (value is double || value is float || value is decimal)
            {
                node.ValueType = JsonValueType.Float;
                node.Value = value.ToString();
            }
            else if (value is bool b)
            {
                node.ValueType = JsonValueType.Boolean;
                node.Value = b.ToString().ToLower();
            }
            else if (value is Dictionary<string, object> dict)
            {
                node.ValueType = JsonValueType.Object;
                node.Children = DictToNodes(dict);
            }
            else if (value is List<object> list)
            {
                node.ValueType = JsonValueType.Array;
                for (int i = 0; i < list.Count; i++)
                {
                    var child = ObjectToNode($"[{i}]", list[i]);
                    node.Children.Add(child);
                }
            }

            return node;
        }

        // ====== 簡易 JSON Parser ======
        private static object ParseValue(string json, ref int pos)
        {
            SkipWhitespace(json, ref pos);
            if (pos >= json.Length) return null;

            char c = json[pos];
            if (c == '{') return ParseObject(json, ref pos);
            if (c == '[') return ParseArray(json, ref pos);
            if (c == '"') return ParseString(json, ref pos);
            if (c == 't' || c == 'f') return ParseBool(json, ref pos);
            if (c == 'n') return ParseNull(json, ref pos);
            return ParseNumber(json, ref pos);
        }

        private static Dictionary<string, object> ParseObject(string json, ref int pos)
        {
            var dict = new Dictionary<string, object>();
            pos++; // skip {
            SkipWhitespace(json, ref pos);
            if (json[pos] == '}') { pos++; return dict; }

            while (pos < json.Length)
            {
                SkipWhitespace(json, ref pos);
                string key = ParseString(json, ref pos);
                SkipWhitespace(json, ref pos);
                pos++; // skip :
                var value = ParseValue(json, ref pos);
                dict[key] = value;
                SkipWhitespace(json, ref pos);
                if (json[pos] == ',') pos++;
                else if (json[pos] == '}') { pos++; break; }
            }
            return dict;
        }

        private static List<object> ParseArray(string json, ref int pos)
        {
            var list = new List<object>();
            pos++; // skip [
            SkipWhitespace(json, ref pos);
            if (json[pos] == ']') { pos++; return list; }

            while (pos < json.Length)
            {
                var value = ParseValue(json, ref pos);
                list.Add(value);
                SkipWhitespace(json, ref pos);
                if (json[pos] == ',') pos++;
                else if (json[pos] == ']') { pos++; break; }
            }
            return list;
        }

        private static string ParseString(string json, ref int pos)
        {
            pos++; // skip opening "
            var sb = new StringBuilder();
            while (pos < json.Length)
            {
                char c = json[pos];
                if (c == '\\') { pos++; sb.Append(json[pos]); }
                else if (c == '"') { pos++; break; }
                else sb.Append(c);
                pos++;
            }
            return sb.ToString();
        }

        private static object ParseNumber(string json, ref int pos)
        {
            int start = pos;
            bool isFloat = false;
            while (pos < json.Length && (char.IsDigit(json[pos]) || json[pos] == '.' ||
                   json[pos] == '-' || json[pos] == '+' || json[pos] == 'e' || json[pos] == 'E'))
            {
                if (json[pos] == '.' || json[pos] == 'e' || json[pos] == 'E') isFloat = true;
                pos++;
            }
            string num = json.Substring(start, pos - start);
            if (isFloat) return double.Parse(num);
            return long.Parse(num);
        }

        private static bool ParseBool(string json, ref int pos)
        {
            if (json.Substring(pos, 4) == "true") { pos += 4; return true; }
            pos += 5; return false;
        }

        private static object ParseNull(string json, ref int pos)
        {
            pos += 4; return null;
        }

        private static void SkipWhitespace(string json, ref int pos)
        {
            while (pos < json.Length && char.IsWhiteSpace(json[pos])) pos++;
        }
    }
}