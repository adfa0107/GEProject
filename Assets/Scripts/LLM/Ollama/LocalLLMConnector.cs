using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

namespace LLM.Ollama
{
    [CreateAssetMenu(fileName = "LocalLLMConnector", menuName = "LocalLLMConnector")]
    public class LocalLLMConnector : LLMConnector
    {
        [Header("Ollama API Configuration")]
        [SerializeField] private string baseUrl = "http://localhost:11434/api/generate";
        [SerializeField] private string model = "llama3";

        [Header("Generation Settings")]
        [SerializeField] private float temperature = 0.7f;
        [SerializeField] private int maxTokens = 2048;
        [SerializeField] private int contextWindow = 4096;

        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = true;

        private string Url => baseUrl;

        /// <summary>
        /// 자연어 프롬프트로부터 GLDL 코드 생성
        /// </summary>
        public override async Task<string> GetResponse(string prompt)
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                Debug.LogError("[LocalLLM] Model name is missing!");
                return null;
            }

            Debug.Log($"[LocalLLM] Get Response by {prompt}");

            string request = GenerateOllamaRequest(prompt);

            int retryCount = 0;
            while (retryCount < 2)
            {
                OllamaResponse response = await GetOllamaResponse(request);

                if (!string.IsNullOrEmpty(response?.response))
                {
                    string responseString = CleanResponse(response.response);
                    Debug.Log($"[LocalLLM] Response:\n{responseString}");
                    return responseString;
                }

                Debug.LogError("[LocalLLM] No valid response received; retrying...");
                retryCount++;
            }

            Debug.LogError("[LocalLLM] No valid response after retries");
            return null;
        }

        private string GenerateOllamaRequest(string prompt)
        {
            var request = new OllamaRequest
            {
                model = model,
                prompt = prompt,
                stream = false,
                options = new OllamaOptions
                {
                    temperature = temperature,
                    num_ctx = contextWindow,
                    num_predict = maxTokens
                }
            };

            string jsonRequest = JsonConvert.SerializeObject(request);
            return jsonRequest;
        }

        private async Task<OllamaResponse> GetOllamaResponse(string request)
        {
            using UnityWebRequest webRequest = new UnityWebRequest(Url, "POST");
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
                Debug.LogError($"[LocalLLM] API Error: {webRequest.error}");
                Debug.LogError($"[LocalLLM] Response: {webRequest.downloadHandler.text}");
                return null;
            }

            string responseText = webRequest.downloadHandler.text;
            if (showDebugLogs) Debug.Log($"[LocalLLM] Raw:\n{responseText}");

            OllamaResponse response = null;
            try
            {
                response = JsonConvert.DeserializeObject<OllamaResponse>(responseText);
            }
            catch (Exception e)
            {
                Debug.LogError($"[LocalLLM] JSON parse error: {e.Message}, raw:\n{responseText}");
            }

            return response;
        }

        /// <summary>
        /// 필요 없는 안내/설명 제거, 코드블록만 남김
        /// </summary>
        private string CleanResponse(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";

            int startCode = raw.IndexOf("```");
            if (startCode != -1)
            {
                int endCode = raw.LastIndexOf("```");
                string codeBlock = raw.Substring(startCode + 3, endCode - startCode - 3);
                return codeBlock.Trim();
            }

            // 코드블록이 없다면 NewFacility/PredefinedFacility부터 끝까지 추출
            string[] lines = raw.Split('\n');
            int startIdx = Array.FindIndex(lines, l =>
                l.Contains("NewFacility") || l.Contains("PredefinedFacility"));
            if (startIdx >= 0)
                return string.Join("\n", lines, startIdx, lines.Length - startIdx).Trim();

            return raw.Trim(); // fallback
        }

        [Serializable]
        private class OllamaRequest
        {
            public string model;
            public string prompt;
            public bool stream;
            public OllamaOptions options;
        }

        [Serializable]
        private class OllamaOptions
        {
            public float temperature;
            public int num_ctx;
            public int num_predict;
        }

        [Serializable]
        private class OllamaResponse
        {
            public string model;
            public string created_at;
            public string response;
            public bool done;
            // 기타 필드는 필요시 추가
        }
    }
}
