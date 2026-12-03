
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Role of the message author<br/>
    /// Default Value: system
    /// </summary>
    public enum ChatCompletionLanguageRequestMessageSystemMessageRole
    {
        /// <summary>
        ///
        /// </summary>
        System,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionLanguageRequestMessageSystemMessageRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionLanguageRequestMessageSystemMessageRole value)
        {
            return value switch
            {
                ChatCompletionLanguageRequestMessageSystemMessageRole.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionLanguageRequestMessageSystemMessageRole? ToEnum(string value)
        {
            return value switch
            {
                "system" => ChatCompletionLanguageRequestMessageSystemMessageRole.System,
                _ => null,
            };
        }
    }
}