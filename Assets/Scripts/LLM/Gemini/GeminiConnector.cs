#define LOG_GET_RESPONSE

using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace LLM.Gemini
{
    [CreateAssetMenu(fileName = "GeminiConnector", menuName = "GeminiConnector")]
    public class GeminiConnector : LLMConnector
    {
        private const string API_BASE_URL = "https://generativelanguage.googleapis.com/v1beta/models/";
        
        [Header("Gemini API Configuration")]
        [SerializeField] private string apiKey = "";
        [SerializeField] private string model = "gemini-2.5-flash";

        [Header("Generation Settings")]
        [SerializeField] private GenerationConfig generationConfig = new GenerationConfig()
        {
            temperature = 0.7f,
            maxOutputTokens = 2048,
            topK = 40,
            topP = 0.95f
        };

        [Header("Safety Settings")]
        [SerializeField] private bool enableSafetySettings = true;
        [SerializeField] private List<SafetySetting> safetySettings = new List<SafetySetting>
        {
            new SafetySetting { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
            new SafetySetting { category = "HARM_CATEGORY_HATE_SPEECH", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
            new SafetySetting { category = "HARM_CATEGORY_SEXUALLY_EXPLICIT", threshold = "BLOCK_MEDIUM_AND_ABOVE" },
            new SafetySetting { category = "HARM_CATEGORY_DANGEROUS_CONTENT", threshold = "BLOCK_MEDIUM_AND_ABOVE" }
        };

        private string URL => $"{API_BASE_URL}{model}:generateContent?key={apiKey}";

        /// <summary>
        /// 자연어 프롬프트로부터 GLDL 코드 생성
        /// </summary>
        public override async Task<string> GetResponse(string prompt)
        {
            if (string.IsNullOrEmpty(apiKey))
            {
#if LOG_GET_RESPONSE
                Debug.LogError("[Gemini] API Key is missing!");
#endif
                return null;
            }

#if LOG_GET_RESPONSE
            Debug.Log($"[Gemini] Get Response by {prompt}");
#endif

            string request = GenerateGeminiRequest(prompt);
            
            while (true)
            {
                GeminiResponse response = await GetGeminiResponse(request);

                if (response?.candidates is { Count: > 0 } && response.candidates[0].content.parts is { Count: > 0 })
                {
                    string responseString = response.candidates[0].content.parts[0].text;
#if LOG_GET_RESPONSE
                    Debug.Log($"[Gemini] Response:\n{responseString}");
#endif
                    return responseString;
                }
            
#if LOG_GET_RESPONSE
                Debug.LogError("[Gemini] No valid response received");
#endif
            }
        }

        private string GenerateGeminiRequest(string prompt)
        {
            GeminiRequest request = new GeminiRequest
            {
                contents = new List<Content>
                {
                    new Content
                    {
                        parts = new List<Part>
                        {
                            new Part { text = prompt }
                        }
                    }
                },
                generationConfig = generationConfig
            };

            if (enableSafetySettings)
            {
                request.safetySettings = safetySettings;
            }
            
            string jsonRequest = JsonConvert.SerializeObject(request);

            return jsonRequest;
        }

        private async Task<GeminiResponse> GetGeminiResponse(string request)
        {
            using UnityWebRequest webRequest = new UnityWebRequest(URL, "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(request);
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
#if LOG_GET_RESPONSE
                Debug.LogError($"[Gemini] API Error: {webRequest.error}");
#endif
#if LOG_GET_RESPONSE
                Debug.LogError($"[Gemini] Response: {webRequest.downloadHandler.text}");
#endif
                return null;
            }

            string responseText = webRequest.downloadHandler.text;
            GeminiResponse response = JsonConvert.DeserializeObject<GeminiResponse>(responseText);

            return response;
        }
    }
}
