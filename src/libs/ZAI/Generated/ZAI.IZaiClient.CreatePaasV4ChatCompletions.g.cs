#nullable enable

namespace ZAI
{
    public partial interface IZaiClient
    {
        /// <summary>
        /// Create a chat completion model that generates AI replies for given conversation messages. It supports multimodal inputs (text, images, audio, video, file), offers configurable parameters (like temperature, max tokens, tool use), and supports both streaming and non-streaming output modes.
        /// </summary>
        /// <param name="acceptLanguage">
        /// Config desired response language for HTTP requests.<br/>
        /// Default Value: en-US,en<br/>
        /// Example: en-US,en
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ZAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ZAI.ChatCompletionResponse> CreatePaasV4ChatCompletionsAsync(

            global::ZAI.ChatCompletionLanguageRequest request,
            global::ZAI.CreatePaasV4ChatCompletionsAcceptLanguage? acceptLanguage = default,
            global::ZAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a chat completion model that generates AI replies for given conversation messages. It supports multimodal inputs (text, images, audio, video, file), offers configurable parameters (like temperature, max tokens, tool use), and supports both streaming and non-streaming output modes.
        /// </summary>
        /// <param name="acceptLanguage">
        /// Config desired response language for HTTP requests.<br/>
        /// Default Value: en-US,en<br/>
        /// Example: en-US,en
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ZAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ZAI.AutoSDKHttpResponse<global::ZAI.ChatCompletionResponse>> CreatePaasV4ChatCompletionsAsResponseAsync(

            global::ZAI.ChatCompletionLanguageRequest request,
            global::ZAI.CreatePaasV4ChatCompletionsAcceptLanguage? acceptLanguage = default,
            global::ZAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a chat completion model that generates AI replies for given conversation messages. It supports multimodal inputs (text, images, audio, video, file), offers configurable parameters (like temperature, max tokens, tool use), and supports both streaming and non-streaming output modes.
        /// </summary>
        /// <param name="acceptLanguage">
        /// Config desired response language for HTTP requests.<br/>
        /// Default Value: en-US,en<br/>
        /// Example: en-US,en
        /// </param>
        /// <param name="model">
        /// The model code to be called. GLM-5.4, GLM-5.3, GLM-5.2, GLM-5.1 are the latest flagship model series, foundational models specifically designed for agent applications.<br/>
        /// Default Value: glm-5.4<br/>
        /// Example: glm-5.4
        /// </param>
        /// <param name="messages">
        /// The current conversation message list as the model’s prompt input, provided in JSON array format, e.g.,`{“role”: “user”, “content”: “Hello”}`. Possible message types include system messages, user messages, assistant messages, and tool messages. Note: The input must not consist of system messages or assistant messages only.
        /// </param>
        /// <param name="doSample">
        /// When do_sample is true, sampling strategy is enabled; when do_sample is false, sampling strategy parameters such as temperature and top_p will not take effect. Default value is `true`.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="stream">
        /// This parameter should be set to false or omitted when using synchronous call. It indicates that the model returns all content at once after generating all content. Default value is false. If set to true, the model will return the generated content in chunks via standard Event Stream. When the Event Stream ends, a `data: [DONE]` message will be returned.<br/>
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="thinking">
        /// Only supported by GLM-4.6 series and higher models. This parameter is used to control whether the model enable the chain of thought.
        /// </param>
        /// <param name="reasoningEffort">
        /// Controls the model's reasoning effort level, takes effect when `thinking` is enabled. Default is `max`, supported by `GLM-5.2` and above. For the `GLM-5.4` `GLM-5.3` `GLM-5.3-FLASH` model, only the `low` / `high` / `max` levels are supported. For the `GLM-5.2` model, for compatibility with other protocols, passing `none` or `minimal` will cause the model to skip thinking; `low` and `medium` will be mapped to `high`; `xhigh` will be mapped to `max`.<br/>
        /// Default Value: max<br/>
        /// Example: max
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature, controls the randomness of the output, must be a positive number within the range: `[0.0, 1.0]`. The default value is `1.0` for all models.<br/>
        /// Default Value: 1F<br/>
        /// Example: 1F
        /// </param>
        /// <param name="topP">
        /// Another method of temperature sampling, value range is: `[0.01, 1.0]`. The default value is `0.95` for all models.<br/>
        /// Default Value: 0.95F<br/>
        /// Example: 0.95F
        /// </param>
        /// <param name="maxTokens">
        /// The maximum number of tokens for model output. All models support a maximum output length of 128K.<br/>
        /// Example: 1024
        /// </param>
        /// <param name="toolStream">
        /// Whether to enable streaming response for Function Calls. Default value is false. Only supported by the GLM-5.4, GLM-5.3, GLM-5.2, GLM-5.1, GLM-5, GLM-4.7, and GLM-4.6 series. Refer to the [Stream Tool Call](/guides/tools/stream-tool)<br/>
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="tools">
        /// A list of tools the model may call. Use this to provide a list of functions the model may generate JSON inputs for. A max of 128 functions are supported.
        /// </param>
        /// <param name="toolChoice">
        /// Controls how the model selects a tool.
        /// </param>
        /// <param name="stop">
        /// Stop word list. Generation stops when the model encounters any specified string. Currently, only one stop word is supported, in the format ["stop_word1"].
        /// </param>
        /// <param name="responseFormat">
        /// Specifies the response format of the model. Defaults to text. Only supported by the `GLM-5.4`, `GLM-5.3-Flash`, and `GLM-5.3` series. `type` supports `text` (plain text output) and `json_object` (JSON output).
        /// </param>
        /// <param name="requestId">
        /// Passed by the user side, needs to be unique; used to distinguish each request, 6–64 characters. If not provided by the user side, the platform will generate one by default.
        /// </param>
        /// <param name="userId">
        /// Unique ID for the end user, 6–128 characters. Avoid using sensitive information.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ZAI.ChatCompletionResponse> CreatePaasV4ChatCompletionsAsync(
            global::System.Collections.Generic.IList<global::ZAI.OneOf<global::ZAI.ChatCompletionLanguageRequestMessageUserMessage, global::ZAI.ChatCompletionLanguageRequestMessageSystemMessage, global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessage, global::ZAI.ChatCompletionLanguageRequestMessageToolMessage>> messages,
            global::ZAI.CreatePaasV4ChatCompletionsAcceptLanguage? acceptLanguage = default,
            global::ZAI.ChatCompletionLanguageRequestModel model = global::ZAI.ChatCompletionLanguageRequestModel.Glm54,
            bool? doSample = default,
            bool? stream = default,
            global::ZAI.ChatThinking? thinking = default,
            global::ZAI.ChatCompletionLanguageRequestReasoningEffort? reasoningEffort = default,
            float? temperature = default,
            float? topP = default,
            int? maxTokens = default,
            bool? toolStream = default,
            global::System.Collections.Generic.IList<global::ZAI.AnyOf<global::ZAI.FunctionToolSchema, global::ZAI.RetrievalToolSchema, global::ZAI.WebSearchToolSchema>>? tools = default,
            global::ZAI.ChatCompletionLanguageRequestToolChoice? toolChoice = default,
            global::System.Collections.Generic.IList<string>? stop = default,
            global::ZAI.ChatCompletionLanguageRequestResponseFormat? responseFormat = default,
            string? requestId = default,
            string? userId = default,
            global::ZAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}