
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace ZAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ReaderRequest? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ReaderResponse? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTimeOffset? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ReaderResponseReaderResult? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ReaderResponseReaderResultExternal? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::ZAI.ReaderResponseReaderResultExternalStylesheet2>? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ReaderResponseReaderResultExternalStylesheet2? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ReaderResponseReaderResultMetadata? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequest? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestModel? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageUserMessage? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageUserMessageRole? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.OneOf<global::System.Collections.Generic.IList<global::ZAI.VisionMultimodalContentItem>, string>? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.VisionMultimodalContentItem>? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItem? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageSystemMessage? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageSystemMessageRole? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessage? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessageRole? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessageToolCall>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessageToolCall? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessageToolCallType? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessageToolCallFunction? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageToolMessage? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestMessageToolMessageRole? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatThinking? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestReasoningEffort? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.AnyOf<global::ZAI.FunctionToolSchema, global::ZAI.RetrievalToolSchema, global::ZAI.WebSearchToolSchema>>? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AnyOf<global::ZAI.FunctionToolSchema, global::ZAI.RetrievalToolSchema, global::ZAI.WebSearchToolSchema>? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.FunctionToolSchema? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.RetrievalToolSchema? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchToolSchema? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestToolChoice? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestResponseFormat? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionLanguageRequestResponseFormatType? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemText? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemTextType? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemImage? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemImageType? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemImageImageUrl? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemVideo? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemVideoType? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemVideoVideoUrl? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemFile? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemFileType? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VisionMultimodalContentItemFileFile? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatThinkingType? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchToolSchemaType? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchObject? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchObjectSearchEngine? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchObjectSearchRecencyFilter? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchObjectContentSize? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchObjectResultSequence? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.FunctionToolSchemaType? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.FunctionObject? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.FunctionParameters? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.RetrievalToolSchemaType? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.RetrievalObject? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionResponse? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.ChatCompletionResponseChoice>? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionResponseChoice? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionResponseMessage? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionResponseUsage? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionResponseUsagePromptTokensDetails? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.WebSearchObjectResponse>? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchObjectResponse? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.ChatCompletionResponseMessageToolCall>? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionResponseMessageToolCall? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ChatCompletionResponseMessageToolCallFunction? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CogVideoX3Request? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CogVideoX3RequestVariant1? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CogVideoX3RequestVariant1Model? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CogVideoX3RequestVariant1Quality? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.OneOf<string, byte[]>>? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.OneOf<string, byte[]>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CogVideoX3RequestVariant1Size? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VideoCommonRequest? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncResponse? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncCreateImageRequest? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncCreateImageRequestModel? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncCreateImageRequestQuality? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncVideoGenerationResponse? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.AsyncVideoGenerationResponseVideoResultItem>? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncVideoGenerationResponseVideoResultItem? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncImageGenerationResponse? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.AsyncImageGenerationResponseImageResultItem>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AsyncImageGenerationResponseImageResultItem? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.VideoResponse? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreateImageRequest? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreateImageRequestModel? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreateImageRequestQuality? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ImageGenerationResponse? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.ImageGenerationResponseDataItem>? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ImageGenerationResponseDataItem? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.ImageGenerationResponseContentFilterItem>? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ImageGenerationResponseContentFilterItem? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.ImageGenerationResponseContentFilterItemRole? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AudioTranscriptionRequest? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AudioTranscriptionRequestModel? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AudioTranscriptionResponse? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.AudioTranscriptionStreamResponse? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequest? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequestModel? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequestMessageUserMessage? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequestMessageUserMessageRole? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequestMessageSystemMessage? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequestMessageSystemMessageRole? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequestMessageAssistantMessage? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerRequestMessageAssistantMessageRole? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.FunctionToolSchema>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerResponse? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TokenizerResponseUsage? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchRequest? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchRequestSearchEngine? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchRequestSearchRecencyFilter? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.WebSearchResponse? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequest? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestAgentId? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.TranslationAgentRequestMessage>? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestMessage? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestMessageRole? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.TranslationAgentRequestMessageContentItem>? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestMessageContentItem? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestMessageContentItemType? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariables? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariablesSourceLang? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariablesTargetLang? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariablesStrategy? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariablesStrategyConfig? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariablesStrategyConfigGeneral? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariablesStrategyConfigCot? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentRequestCustomVariablesStrategyConfigCotReasonLang? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentResponse? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.TranslationAgentResponseChoice>? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentResponseChoice? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentResponseChoiceMessages? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentResponseChoiceMessagesContent? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.TranslationAgentResponseUsage? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequest? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestAgentId? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.SpecialEffectsVideosAgentRequestMessage>? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestMessage? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestMessageRole? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestMessageContentItemText? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestMessageContentItemTextType? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestMessageContentItemImageUrl? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestMessageContentItemImageUrlType? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestCustomVariables? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentRequestCustomVariablesTemplate? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentResponse? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentResponseVariant1? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentError? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.SpecialEffectsVideosAgentErrorError? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentRequest? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentRequestAgentId? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentRequestMessage>? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentRequestMessage? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentRequestMessageRole? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentRequestMessageContentItem>? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentRequestMessageContentItem? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentRequestMessageContentItemType? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentResponse? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentResponseChoice>? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentResponseChoice? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentResponseChoiceMessageItem>? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentResponseChoiceMessageItem? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentResponseChoiceMessageItemContentItem>? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentResponseChoiceMessageItemContentItem? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentResponseChoiceMessageItemContentItemObject? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentResponseError? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CommonAgentResultRequest? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationRequest? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationRequestCustomVariables? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentConversationRequestCustomVariablesPage>? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationRequestCustomVariablesPage? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationResponse? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentConversationResponseChoice>? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationResponseChoice? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentConversationResponseChoiceMessageItem>? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationResponseChoiceMessageItem? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.GlmSlideAgentConversationResponseChoiceMessageItemContentItem>? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationResponseChoiceMessageItemContentItem? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GlmSlideAgentConversationResponseError? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CommonAgentResultResponse? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.CommonAgentResultResponseChoice>? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CommonAgentResultResponseChoice? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.CommonAgentResultResponseChoiceMessageItem>? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CommonAgentResultResponseChoiceMessageItem? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.CommonAgentResultResponseChoiceMessageItemContentItem>? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CommonAgentResultResponseChoiceMessageItemContentItem? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.LayoutParsingRequest? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.LayoutParsingRequestModel? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.LayoutParsingResponse? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ZAI.LayoutDetail>>? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.LayoutDetail>? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.LayoutDetail? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.DataInfo? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.LayoutParsingResponseUsage? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.LayoutParsingResponseUsagePromptTokensDetails? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.LayoutDetailLabel? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ZAI.PageInfo>? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.PageInfo? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.BadRequestData? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.UnauthorizedData? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.NotFoundData? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.Error? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreatePaasV4FilesRequest? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreatePaasV4FilesRequestPurpose? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.OneOf<global::ZAI.TranslationAgentRequest, global::ZAI.SpecialEffectsVideosAgentRequest, global::ZAI.GlmSlideAgentRequest>? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreatePaasV4ChatCompletionsAcceptLanguage? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreatePaasV4VideosGenerationsAcceptLanguage? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.GetPaasV4AsyncResultAcceptLanguage? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreatePaasV4WebSearchAcceptLanguage? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreateAgentsAcceptLanguage? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreateAgentsAsyncResultAcceptLanguage? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreateAgentsConversationAcceptLanguage? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.OneOf<global::ZAI.AsyncVideoGenerationResponse, global::ZAI.AsyncImageGenerationResponse>? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.CreatePaasV4FilesResponse? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.OneOf<global::ZAI.TranslationAgentResponse, global::ZAI.SpecialEffectsVideosAgentResponse?, global::ZAI.GlmSlideAgentResponse>? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ZAI.OneOf<global::ZAI.Error, global::ZAI.SpecialEffectsVideosAgentError>? Type229 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::ZAI.OneOf<global::System.Collections.Generic.List<global::ZAI.VisionMultimodalContentItem>, string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.VisionMultimodalContentItem>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.ChatCompletionLanguageRequestMessageAssistantMessageToolCall>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.AnyOf<global::ZAI.FunctionToolSchema, global::ZAI.RetrievalToolSchema, global::ZAI.WebSearchToolSchema>>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.ChatCompletionResponseChoice>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.WebSearchObjectResponse>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.ChatCompletionResponseMessageToolCall>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.OneOf<string, byte[]>>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.AsyncVideoGenerationResponseVideoResultItem>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.AsyncImageGenerationResponseImageResultItem>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.ImageGenerationResponseDataItem>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.ImageGenerationResponseContentFilterItem>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.FunctionToolSchema>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.TranslationAgentRequestMessage>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.TranslationAgentRequestMessageContentItem>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.TranslationAgentResponseChoice>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.SpecialEffectsVideosAgentRequestMessage>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentRequestMessage>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentRequestMessageContentItem>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentResponseChoice>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentResponseChoiceMessageItem>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentResponseChoiceMessageItemContentItem>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentConversationRequestCustomVariablesPage>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentConversationResponseChoice>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentConversationResponseChoiceMessageItem>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.GlmSlideAgentConversationResponseChoiceMessageItemContentItem>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.CommonAgentResultResponseChoice>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.CommonAgentResultResponseChoiceMessageItem>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.CommonAgentResultResponseChoiceMessageItemContentItem>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::ZAI.LayoutDetail>>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.LayoutDetail>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ZAI.PageInfo>? ListType33 { get; set; }
    }
}