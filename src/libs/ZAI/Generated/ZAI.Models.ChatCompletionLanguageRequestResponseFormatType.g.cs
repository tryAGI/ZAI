
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Output format type: text for plain text, json_object for JSON-formatted output.<br/>
    /// Default Value: text
    /// </summary>
    public enum ChatCompletionLanguageRequestResponseFormatType
    {
        /// <summary>
        /// text for plain text, json_object for JSON-formatted output.
        /// </summary>
        JsonObject,
        /// <summary>
        /// text for plain text, json_object for JSON-formatted output.
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionLanguageRequestResponseFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionLanguageRequestResponseFormatType value)
        {
            return value switch
            {
                ChatCompletionLanguageRequestResponseFormatType.JsonObject => "json_object",
                ChatCompletionLanguageRequestResponseFormatType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionLanguageRequestResponseFormatType? ToEnum(string value)
        {
            return value switch
            {
                "json_object" => ChatCompletionLanguageRequestResponseFormatType.JsonObject,
                "text" => ChatCompletionLanguageRequestResponseFormatType.Text,
                _ => null,
            };
        }
    }
}