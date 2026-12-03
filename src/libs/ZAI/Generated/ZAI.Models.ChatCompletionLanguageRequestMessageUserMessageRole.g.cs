
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Role of the message author<br/>
    /// Default Value: user
    /// </summary>
    public enum ChatCompletionLanguageRequestMessageUserMessageRole
    {
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionLanguageRequestMessageUserMessageRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionLanguageRequestMessageUserMessageRole value)
        {
            return value switch
            {
                ChatCompletionLanguageRequestMessageUserMessageRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionLanguageRequestMessageUserMessageRole? ToEnum(string value)
        {
            return value switch
            {
                "user" => ChatCompletionLanguageRequestMessageUserMessageRole.User,
                _ => null,
            };
        }
    }
}