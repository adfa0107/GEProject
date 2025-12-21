using System.Collections.Generic;
using UnityEngine;

namespace GLDL
{
    /// <summary>
    /// GLDL 코드를 파싱하여 제약조건 생성
    /// </summary>
    public static class Parser
    {
        public static void Parse(string gldlCode, List<Constraint> constraints)
        {
            constraints.Clear();
        
            if (string.IsNullOrEmpty(gldlCode))
            {
                Debug.LogError("[Parser] GLDL code is empty!");
                return;
            }

            string[] lines = gldlCode.Split(new[] { "\n", "\r\n" }, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();

                // 주석 및 빈 줄 제거
                if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith("#"))
                    continue;

                Constraint constraint = Constraint.TryParse(trimmedLine);
                if (constraint != null)
                {
                    constraints.Add(constraint);
                }
            }

            Debug.Log($"[Parser] Parsed {constraints.Count} constraints from GLDL code");
        }
    }
}
