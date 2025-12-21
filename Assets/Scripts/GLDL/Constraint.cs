using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using GLDL.Constraints;
using Optimization;
using UnityEngine;

namespace GLDL
{
    /// <summary>
    /// GLDL (Game Level Description Language) 제약조건의 기본 클래스
    /// </summary>
    [Serializable]
    public abstract class Constraint
    {
        /// <summary>
        /// 파라미터 딕셔너리로부터 클래스의 필드를 설정합니다.
        /// </summary>
        public abstract void SetParameters(Dictionary<string, string> parameters);

        /// <summary>
        /// 이 제약조건에 대한 페널티 값을 계산합니다.
        /// </summary>
        public abstract float CalculatePenalty(LevelState state);

        /// <summary>
        /// GLDL 한 줄을 파싱하여 해당하는 Constraint 객체를 생성합니다.
        /// </summary>
        public static Constraint TryParse(string line)
        {
            string[] parts = line.Split(new[] { '|' }, 2);
            if (parts.Length < 2) return null; // 형식 오류

            string namePart = parts[0].Trim();
            string parameterString = parts[1].Trim();

            var parameters = parameterString.Split(';')
                .Select(p => p.Trim().Split('='))
                .Where(p => p.Length == 2)
                .ToDictionary(p => p[0].Trim(), p => p[1].Trim(), StringComparer.OrdinalIgnoreCase);

            string[] nameParts = namePart.Split(new[] { '=' }, 2);
            string facilityName = null;
            string constraintName;

            if (nameParts.Length > 1)
            {
                facilityName = nameParts[0].Trim();
                constraintName = nameParts[1].Trim();
            }
            else
            {
                constraintName = namePart;
                // 좌변에 이름 없는 경우, 파라미터에서 보충
                if (parameters.TryGetValue("facilityName", out var fname))
                    facilityName = fname;
                // NewFacility도 예외적으로 가능. 혹시 name 파라미터 등을 쓸 수도 있음.
                else if (parameters.TryGetValue("name", out var altname))
                    facilityName = altname;
            }

            Constraint constraint = null;
            switch (constraintName)
            {
                case "NewFacility":
                    constraint = new NewFacility(facilityName);
                    break;
                case "PredefinedFacility":
                    constraint = new PredefinedFacility(facilityName);
                    break;
                case "Near":
                    constraint = new Near();
                    break;
                case "Far":
                    constraint = new Far();
                    break;
                case "CanSee":
                    constraint = new CanSee();
                    break;
                case "Alignment":
                    constraint = new Alignment();
                    break;
                case "Focus":
                    constraint = new Focus();
                    break;
                case "PlaceByWall":
                    constraint = new PlaceByWall();
                    break;
                case "PlaceAroundPosition":
                    constraint = new PlaceAroundPosition();
                    break;
                case "PlaceInRange":
                    constraint = new PlaceInRange();
                    break;
                case "OnPath":
                    constraint = new OnPath(facilityName);
                    break;
                case "NotOnPath":    // <--- LLM이 혹시 이걸로 줄 수도 있으니 같이 처리
                    constraint = new OnPath(facilityName);
                    break;
                default:
                    Debug.LogWarning($"[Parser] Unknown constraint name: {constraintName}");
                    return null;
            }
            
            constraint.SetParameters(parameters);
            return constraint;
        }
    }
}
