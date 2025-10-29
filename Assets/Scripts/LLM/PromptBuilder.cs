using UnityEngine;
using System.Text;

public class PromptBuilder : MonoBehaviour
{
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

    public string BuildUserPrompt(string userDescription)
    {
        return $"Generate GLDL code for: {userDescription}";
    }
}