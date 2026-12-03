
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Specifies the response format of the model. Defaults to text. Only supported by the `GLM-5.4`, `GLM-5.3-Flash`, and `GLM-5.3` series. `type` supports `text` (plain text output) and `json_object` (JSON output).
    /// </summary>
    public sealed partial class ChatCompletionLanguageRequestResponseFormat
    {
        /// <summary>
        /// Output format type: text for plain text, json_object for JSON-formatted output.<br/>
        /// Default Value: text
        /// </summary>
        /// <default>global::ZAI.ChatCompletionLanguageRequestResponseFormatType.Text</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ZAI.JsonConverters.ChatCompletionLanguageRequestResponseFormatTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ZAI.ChatCompletionLanguageRequestResponseFormatType Type { get; set; } = global::ZAI.ChatCompletionLanguageRequestResponseFormatType.Text;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatCompletionLanguageRequestResponseFormat" /> class.
        /// </summary>
        /// <param name="type">
        /// Output format type: text for plain text, json_object for JSON-formatted output.<br/>
        /// Default Value: text
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatCompletionLanguageRequestResponseFormat(
            global::ZAI.ChatCompletionLanguageRequestResponseFormatType type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatCompletionLanguageRequestResponseFormat" /> class.
        /// </summary>
        public ChatCompletionLanguageRequestResponseFormat()
        {
        }

    }
}