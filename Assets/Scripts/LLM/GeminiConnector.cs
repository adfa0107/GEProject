using UnityEngine;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class GeminiConnector : MonoBehaviour
{
    [Header("Gemini API Configuration")]
    [SerializeField] private string apiKey = "";
    [SerializeField] private string model = "gemini-2.5-flash";

    private const string API_BASE_URL = "https://generativelanguage.googleapis.com/v1beta/models/";

    [Header("Generation Settings")]
    [SerializeField] private float temperature = 0.7f;
    [SerializeField] private int maxOutputTokens = 2048;
    [SerializeField] private int topK = 40;
    [SerializeField] private float topP = 0.95f;

    [Header("Safety Settings")]
    [SerializeField] private bool enableSafetySettings = true;

    void Awake()
    {
        // 환경변수에서 API 키 로드
        if (string.IsNullOrEmpty(apiKey))
        {
            apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        }

        // .env 파일에서 로드
        if (string.IsNullOrEmpty(apiKey))
        {
            apiKey = LoadAPIKeyFromEnvFile();
            Debug.Log("API Key loaded");
        }

        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogError("[Gemini] API Key not found!");
        }
    }

    /// <summary>
    /// 자연어 프롬프트로부터 GLDL 코드 생성
    /// </summary>
    public async Task<string> GenerateGLDL(string userPrompt)
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogError("[Gemini] API Key is missing!");
            return null;
        }

        Debug.Log($"[Gemini] Generating GLDL for prompt: {userPrompt}");

        // 프롬프트 구성
        string systemInstruction = BuildSystemPrompt();
        string fullPrompt = $"{systemInstruction}\n\nUser Request: {userPrompt}\n\nGenerate GLDL code:";

        // API 요청 생성
        GeminiRequest request = new GeminiRequest
        {
            contents = new List<Content>
            {
                new Content
                {
                    parts = new List<Part>
                    {
                        new Part { text = fullPrompt }
                    }
                }
            },
            generationConfig = new GenerationConfig
            {
                temperature = temperature,
                maxOutputTokens = maxOutputTokens,
                topK = topK,
                topP = topP
            }
        };

        if (enableSafetySettings)
        {
            request.safetySettings = GetDefaultSafetySettings();
        }

        string jsonRequest = JsonConvert.SerializeObject(request);
        string url = $"{API_BASE_URL}{model}:generateContent?key={apiKey}";

        using (UnityWebRequest webRequest = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonRequest);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            var operation = webRequest.SendWebRequest();

            while (!operation.isDone)
            {
                await Task.Yield();
            }

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[Gemini] API Error: {webRequest.error}");
                Debug.LogError($"[Gemini] Response: {webRequest.downloadHandler.text}");
                return null;
            }

            string responseText = webRequest.downloadHandler.text;
            GeminiResponse response = JsonConvert.DeserializeObject<GeminiResponse>(responseText);

            if (response?.candidates != null && response.candidates.Count > 0)
            {
                string gldlCode = response.candidates[0].content.parts[0].text;
                gldlCode = CleanGLDLCode(gldlCode);

                Debug.Log($"[Gemini] GLDL Generated:\n{gldlCode}");
                return gldlCode;
            }

            Debug.LogError("[Gemini] No valid response received");
            return null;
        }
    }

    /// <summary>
    /// GLDL 코드 정리
    /// </summary>
    private string CleanGLDLCode(string rawCode)
    {
        //rawCode = System.Text.RegularExpressions.Regex.Replace(rawCode, @"```
        rawCode = System.Text.RegularExpressions.Regex.Replace(rawCode, @"```", "");
        return rawCode.Trim();
    }

    /// <summary>
    /// 시스템 프롬프트 빌드 (PromptBuilder 없이)
    /// </summary>
    private string BuildSystemPrompt()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        sb.AppendLine("You are a game level designer. Generate GLDL code ONLY.");
        sb.AppendLine();
        sb.AppendLine("EXAMPLE OUTPUT:");
        sb.AppendLine("entrance = NewFacility(N=1, T=['door'], dimensions=(1,0.2,2))");
        sb.AppendLine("enemy = NewFacility(N=3, T=['enemy'], dimensions=(1,1,2))");
        sb.AppendLine("item = NewFacility(N=5, T=['item'], dimensions=(0.5,0.5,0.5))");
        sb.AppendLine("Near(enemy, item, 5)");
        sb.AppendLine();
        sb.AppendLine("RULES:");
        sb.AppendLine("1. MUST output facility definitions");
        sb.AppendLine("2. Use exact format: facility_name = NewFacility(...)");
        sb.AppendLine("3. No explanations");
        sb.AppendLine("4. Multiple facilities required");

        return sb.ToString();
    }

    /// <summary>
    /// 기본 안전 설정
    /// </summary>
    private List<SafetySetting> GetDefaultSafetySettings()
    {
        return new List<SafetySetting>
        {
            new SafetySetting { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
            new SafetySetting { category = "HARM_CATEGORY_HATE_SPEECH", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
            new SafetySetting { category = "HARM_CATEGORY_SEXUALLY_EXPLICIT", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
            new SafetySetting { category = "HARM_CATEGORY_DANGEROUS_CONTENT", threshold = "BLOCK_MEDIUM_AND_ABOVE" }
        };
    }

    /// <summary>
    /// .env 파일에서 API 키 로드
    /// </summary>
    private string LoadAPIKeyFromEnvFile()
    {
        string envPath = System.IO.Path.Combine(Application.streamingAssetsPath, ".env");

        if (System.IO.File.Exists(envPath))
        {
            string[] lines = System.IO.File.ReadAllLines(envPath);
            foreach (string line in lines)
            {
                if (line.StartsWith("GEMINI_API_KEY="))
                {
                    return line.Replace("GEMINI_API_KEY=", "").Trim();
                }
            }
        }

        return null;
    }
}

// ============================================
// Gemini API 데이터 구조
// ============================================

[System.Serializable]
public class GeminiRequest
{
    public List<Content> contents;
    public GenerationConfig generationConfig;
    public List<SafetySetting> safetySettings;
}

[System.Serializable]
public class Content
{
    public List<Part> parts;
    public string role = "user";
}

[System.Serializable]
public class Part
{
    public string text;
}

[System.Serializable]
public class GenerationConfig
{
    public float temperature;
    public int maxOutputTokens;
    public int topK;
    public float topP;
}

[System.Serializable]
public class SafetySetting
{
    public string category;
    public string threshold;
}

[System.Serializable]
public class GeminiResponse
{
    public List<Candidate> candidates;
    public PromptFeedback promptFeedback;
    public UsageMetadata usageMetadata;
}

[System.Serializable]
public class Candidate
{
    public Content content;
    public string finishReason;
    public int index;
    public List<SafetyRating> safetyRatings;
}

[System.Serializable]
public class SafetyRating
{
    public string category;
    public string probability;
}

[System.Serializable]
public class PromptFeedback
{
    public List<SafetyRating> safetyRatings;
}

[System.Serializable]
public class UsageMetadata
{
    public int promptTokenCount;
    public int candidatesTokenCount;
    public int totalTokenCount;
}
