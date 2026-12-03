
#nullable enable

namespace ZAI
{
    /// <summary>
    /// Function call information, not empty when type is function
    /// </summary>
    public sealed partial class ChatCompletionLanguageRequestMessageAssistantMessageToolCallFunction
    {
        /// <summary>
        /// Function name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Function parameters, JSON format string
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arguments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Arguments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatCompletionLanguageRequestMessageAssistantMessageToolCallFunction" /> class.
        /// </summary>
        /// <param name="name">
        /// Function name
        /// </param>
        /// <param name="arguments">
        /// Function parameters, JSON format string
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatCompletionLanguageRequestMessageAssistantMessageToolCallFunction(
            string name,
            string arguments)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Arguments = arguments ?? throw new global::System.ArgumentNullException(nameof(arguments));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatCompletionLanguageRequestMessageAssistantMessageToolCallFunction" /> class.
        /// </summary>
        public ChatCompletionLanguageRequestMessageAssistantMessageToolCallFunction()
        {
        }

    }
}