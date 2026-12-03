
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Role of the message author<br/>
    /// Default Value: tool
    /// </summary>
    public enum ChatCompletionLanguageRequestMessageToolMessageRole
    {
        /// <summary>
        ///
        /// </summary>
        Tool,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionLanguageRequestMessageToolMessageRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionLanguageRequestMessageToolMessageRole value)
        {
            return value switch
            {
                ChatCompletionLanguageRequestMessageToolMessageRole.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionLanguageRequestMessageToolMessageRole? ToEnum(string value)
        {
            return value switch
            {
                "tool" => ChatCompletionLanguageRequestMessageToolMessageRole.Tool,
                _ => null,
            };
        }
    }
}