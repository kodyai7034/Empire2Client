using System.Collections.Generic;
using System.Text;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Shared JSON utilities. Pure C#, no Unity dependency.
    /// Replaces hand-built JSON throughout the codebase with a single reusable implementation.
    /// </summary>
    public static class JsonHelper
    {
        /// <summary>
        /// Escape a string for safe inclusion in a JSON value.
        /// Handles backslash, double-quote, and newline.
        /// </summary>
        public static string EscapeJson(string s) =>
            s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");

        /// <summary>
        /// Build a JSON object from key-value tuples.
        /// Strings are escaped and quoted. Numbers pass through as-is.
        /// Adding a new field is one line, not string surgery.
        /// </summary>
        public static string BuildObject(params (string key, object value)[] fields)
        {
            var sb = new StringBuilder("{");
            for (int i = 0; i < fields.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('"').Append(fields[i].key).Append("\":");

                var val = fields[i].value;
                if (val is string s)
                    sb.Append('"').Append(EscapeJson(s)).Append('"');
                else if (val is bool b)
                    sb.Append(b ? "true" : "false");
                else if (val is float f)
                    sb.Append(f.ToString(System.Globalization.CultureInfo.InvariantCulture));
                else if (val is double d)
                    sb.Append(d.ToString(System.Globalization.CultureInfo.InvariantCulture));
                else if (val == null)
                    sb.Append("null");
                else
                    sb.Append(val);
            }
            sb.Append('}');
            return sb.ToString();
        }

        /// <summary>
        /// Parse a JSON array of objects into a list of JsonRow accessors.
        /// Handles nested braces correctly (depth tracking).
        /// </summary>
        public static List<JsonRow> ParseArray(string json)
        {
            var result = new List<JsonRow>();
            if (string.IsNullOrEmpty(json)) return result;

            json = json.Trim();
            if (json.Length == 0 || json[0] != '[') return result;
            if (json == "[]") return result;

            int depth = 0;
            int objStart = -1;
            for (int i = 0; i < json.Length; i++)
            {
                if (json[i] == '{') { if (depth == 0) objStart = i; depth++; }
                if (json[i] == '}') { depth--; if (depth == 0 && objStart >= 0) { result.Add(new JsonRow(ParseObject(json.Substring(objStart, i - objStart + 1)))); objStart = -1; } }
            }

            return result;
        }

        /// <summary>
        /// Parse a flat JSON object into a string dictionary.
        /// Handles string values, numeric values, and escaped characters.
        /// </summary>
        public static Dictionary<string, string> ParseObject(string json)
        {
            var dict = new Dictionary<string, string>();
            json = json.Trim('{', '}');

            var sb = new StringBuilder();
            bool escaped = false;
            string currentKey = "";
            int state = 0; // 0=seeking key, 1=in key, 2=seeking colon, 3=seeking value, 4=in value
            bool valueIsString = false;

            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];
                if (escaped) { sb.Append(c); escaped = false; continue; }
                if (c == '\\') { escaped = true; sb.Append(c); continue; }

                switch (state)
                {
                    case 0: if (c == '"') { state = 1; sb.Clear(); } break;
                    case 1: if (c == '"') { currentKey = sb.ToString(); state = 2; } else sb.Append(c); break;
                    case 2: if (c == ':') { state = 3; sb.Clear(); } break;
                    case 3:
                        if (c == '"') { state = 4; valueIsString = true; sb.Clear(); }
                        else if (!char.IsWhiteSpace(c)) { state = 4; valueIsString = false; sb.Clear(); sb.Append(c); }
                        break;
                    case 4:
                        if (valueIsString)
                        {
                            if (c == '"') { dict[currentKey] = sb.ToString(); state = 0; }
                            else sb.Append(c);
                        }
                        else
                        {
                            if (c == ',' || c == '}') { dict[currentKey] = sb.ToString().Trim(); state = 0; }
                            else sb.Append(c);
                        }
                        break;
                }
            }
            if (state == 4 && !valueIsString) dict[currentKey] = sb.ToString().Trim();

            return dict;
        }
    }

    /// <summary>
    /// Typed accessor for a parsed JSON row. Avoids raw dictionary access.
    /// </summary>
    public readonly struct JsonRow
    {
        private readonly Dictionary<string, string> data;

        public JsonRow(Dictionary<string, string> data) => this.data = data;

        public string GetString(string key) =>
            data != null && data.TryGetValue(key, out var val) ? val : "";

        public int GetInt(string key) =>
            data != null && data.TryGetValue(key, out var val) && int.TryParse(val, out var i) ? i : 0;

        public float GetFloat(string key) =>
            data != null && data.TryGetValue(key, out var val) && float.TryParse(val, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var f) ? f : 0f;

        public bool GetBool(string key) =>
            data != null && data.TryGetValue(key, out var val) && bool.TryParse(val, out var b) && b;
    }
}
