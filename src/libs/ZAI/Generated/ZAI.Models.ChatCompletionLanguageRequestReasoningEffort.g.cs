
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Controls the model's reasoning effort level, takes effect when `thinking` is enabled. Default is `max`, supported by `GLM-5.2` and above. For the `GLM-5.4` `GLM-5.3` `GLM-5.3-FLASH` model, only the `low` / `high` / `max` levels are supported. For the `GLM-5.2` model, for compatibility with other protocols, passing `none` or `minimal` will cause the model to skip thinking; `low` and `medium` will be mapped to `high`; `xhigh` will be mapped to `max`.<br/>
    /// Default Value: max<br/>
    /// Example: max
    /// </summary>
    public enum ChatCompletionLanguageRequestReasoningEffort
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Max,
        /// <summary>
        ///
        /// </summary>
        Medium,
        /// <summary>
        ///
        /// </summary>
        Minimal,
        /// <summary>
        ///
        /// </summary>
        None,
        /// <summary>
        ///
        /// </summary>
        Xhigh,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionLanguageRequestReasoningEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionLanguageRequestReasoningEffort value)
        {
            return value switch
            {
                ChatCompletionLanguageRequestReasoningEffort.High => "high",
                ChatCompletionLanguageRequestReasoningEffort.Low => "low",
                ChatCompletionLanguageRequestReasoningEffort.Max => "max",
                ChatCompletionLanguageRequestReasoningEffort.Medium => "medium",
                ChatCompletionLanguageRequestReasoningEffort.Minimal => "minimal",
                ChatCompletionLanguageRequestReasoningEffort.None => "none",
                ChatCompletionLanguageRequestReasoningEffort.Xhigh => "xhigh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionLanguageRequestReasoningEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => ChatCompletionLanguageRequestReasoningEffort.High,
                "low" => ChatCompletionLanguageRequestReasoningEffort.Low,
                "max" => ChatCompletionLanguageRequestReasoningEffort.Max,
                "medium" => ChatCompletionLanguageRequestReasoningEffort.Medium,
                "minimal" => ChatCompletionLanguageRequestReasoningEffort.Minimal,
                "none" => ChatCompletionLanguageRequestReasoningEffort.None,
                "xhigh" => ChatCompletionLanguageRequestReasoningEffort.Xhigh,
                _ => null,
            };
        }
    }
}