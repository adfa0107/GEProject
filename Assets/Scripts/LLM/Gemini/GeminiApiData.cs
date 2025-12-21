using System;
using System.Collections.Generic;

namespace LLM.Gemini
{
    [Serializable]
    public class Candidate
    {
        public Content content;
        public string finishReason;
        public int index;
        public List<SafetyRating> safetyRatings;
    }

    [Serializable]
    public class Content
    {
        public List<Part> parts;
        public string role = "user";
    }

    [Serializable]
    public class GeminiRequest
    {
        public List<Content> contents;
        public GenerationConfig generationConfig;
        public List<SafetySetting> safetySettings;
    }

    [Serializable]
    public class GeminiResponse
    {
        public List<Candidate> candidates;
        public PromptFeedback promptFeedback;
        public UsageMetadata usageMetadata;
    }

    [Serializable]
    public class GenerationConfig
    {
        public float temperature;
        public int maxOutputTokens;
        public int topK;
        public float topP;
    }

    [Serializable]
    public class Part
    {
        public string text;
    }

    [Serializable]
    public class PromptFeedback
    {
        public List<SafetyRating> safetyRatings;
    }

    [Serializable]
    public class SafetyRating
    {
        public string category;
        public string probability;
    }

    [Serializable]
    public class SafetySetting
    {
        public string category;
        public string threshold;
    }

    [Serializable]
    public class UsageMetadata
    {
        public int promptTokenCount;
        public int candidatesTokenCount;
        public int totalTokenCount;
    }
}
