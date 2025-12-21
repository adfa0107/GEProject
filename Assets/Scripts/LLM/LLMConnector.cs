using System.Threading.Tasks;
using UnityEngine;

namespace LLM
{
    public abstract class LLMConnector : ScriptableObject
    {
        public abstract Task<string> GetResponse(string prompt);
    }
}