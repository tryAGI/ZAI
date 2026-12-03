
#nullable enable

namespace ZAI
{
    /// <summary>
    /// The model code to be called. GLM-5.4, GLM-5.3, GLM-5.2, GLM-5.1 are the latest flagship model series, foundational models specifically designed for agent applications.<br/>
    /// Default Value: glm-5.4<br/>
    /// Example: glm-5.4
    /// </summary>
    public enum ChatCompletionLanguageRequestModel
    {
        /// <summary>
        ///
        /// </summary>
        Glm46,
        /// <summary>
        ///
        /// </summary>
        Glm47,
        /// <summary>
        ///
        /// </summary>
        Glm5,
        /// <summary>
        ///
        /// </summary>
        Glm51,
        /// <summary>
        ///
        /// </summary>
        Glm52,
        /// <summary>
        ///
        /// </summary>
        Glm53,
        /// <summary>
        ///
        /// </summary>
        Glm53Flash,
        /// <summary>
        ///
        /// </summary>
        Glm53Flashx,
        /// <summary>
        ///
        /// </summary>
        Glm53FlashxLegal,
        /// <summary>
        ///
        /// </summary>
        Glm54,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionLanguageRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionLanguageRequestModel value)
        {
            return value switch
            {
                ChatCompletionLanguageRequestModel.Glm46 => "glm-4.6",
                ChatCompletionLanguageRequestModel.Glm47 => "glm-4.7",
                ChatCompletionLanguageRequestModel.Glm5 => "glm-5",
                ChatCompletionLanguageRequestModel.Glm51 => "glm-5.1",
                ChatCompletionLanguageRequestModel.Glm52 => "glm-5.2",
                ChatCompletionLanguageRequestModel.Glm53 => "glm-5.3",
                ChatCompletionLanguageRequestModel.Glm53Flash => "glm-5.3-flash",
                ChatCompletionLanguageRequestModel.Glm53Flashx => "glm-5.3-flashx",
                ChatCompletionLanguageRequestModel.Glm53FlashxLegal => "glm-5.3-flashx-legal",
                ChatCompletionLanguageRequestModel.Glm54 => "glm-5.4",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionLanguageRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "glm-4.6" => ChatCompletionLanguageRequestModel.Glm46,
                "glm-4.7" => ChatCompletionLanguageRequestModel.Glm47,
                "glm-5" => ChatCompletionLanguageRequestModel.Glm5,
                "glm-5.1" => ChatCompletionLanguageRequestModel.Glm51,
                "glm-5.2" => ChatCompletionLanguageRequestModel.Glm52,
                "glm-5.3" => ChatCompletionLanguageRequestModel.Glm53,
                "glm-5.3-flash" => ChatCompletionLanguageRequestModel.Glm53Flash,
                "glm-5.3-flashx" => ChatCompletionLanguageRequestModel.Glm53Flashx,
                "glm-5.3-flashx-legal" => ChatCompletionLanguageRequestModel.Glm53FlashxLegal,
                "glm-5.4" => ChatCompletionLanguageRequestModel.Glm54,
                _ => null,
            };
        }
    }
}