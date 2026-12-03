
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Tool type, supports web_search, retrieval, function
    /// </summary>
    public enum ChatCompletionLanguageRequestMessageAssistantMessageToolCallType
    {
        /// <summary>
        ///
        /// </summary>
        Function,
        /// <summary>
        ///
        /// </summary>
        Retrieval,
        /// <summary>
        ///
        /// </summary>
        WebSearch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionLanguageRequestMessageAssistantMessageToolCallTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionLanguageRequestMessageAssistantMessageToolCallType value)
        {
            return value switch
            {
                ChatCompletionLanguageRequestMessageAssistantMessageToolCallType.Function => "function",
                ChatCompletionLanguageRequestMessageAssistantMessageToolCallType.Retrieval => "retrieval",
                ChatCompletionLanguageRequestMessageAssistantMessageToolCallType.WebSearch => "web_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionLanguageRequestMessageAssistantMessageToolCallType? ToEnum(string value)
        {
            return value switch
            {
                "function" => ChatCompletionLanguageRequestMessageAssistantMessageToolCallType.Function,
                "retrieval" => ChatCompletionLanguageRequestMessageAssistantMessageToolCallType.Retrieval,
                "web_search" => ChatCompletionLanguageRequestMessageAssistantMessageToolCallType.WebSearch,
                _ => null,
            };
        }
    }
}