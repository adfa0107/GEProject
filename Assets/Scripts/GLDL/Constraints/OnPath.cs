using System.Collections.Generic;
using System.Linq;
using Optimization;
using UnityEngine;

namespace GLDL.Constraints
{
    [GLDLDescription("Ensures a facility is NOT on the path.")] // NotOnPath와 혼용 가능하도록 설명
    [System.Serializable]
    public class OnPath : Constraint
    {
        public string facilityName; // 제약 대상 시설 이름 (예: "tree")

        // 파서가 "OnPath(facilityName)" 형태를 읽을 때 호출됨
        // 예: OnPath(tree) -> key없이 값만 오거나, facility=tree 형태로 올 수 있음
        public override void SetParameters(Dictionary<string, string> parameters)
        {
            // 1. 딕셔너리에 'facility' 키가 있거나
            if (parameters.TryGetValue("facility", out var f))
            {
                facilityName = f;
            }
            // 2. 혹은 파서 구현에 따라 키 없이 첫 번째 인자로 들어올 수도 있음 (상황에 따라 다름)
            // 현재 Parser.TryParse 구현을 보면 'Constraint.TryParse'에서 생성자를 호출할 때
            // 인자를 넘겨주지 않고 기본 생성자 후 SetParameters를 호출함.
            // 만약 "OnPath(tree)" 라고 썼다면, Parser에서 키가 없는 값은 어떻게 처리되는지 확인 필요.
            // 보통 'default' 키나 숫자 키로 들어오거나, Parser 쪽에서 수정이 필요할 수 있음.
            // 여기서는 안전하게 'facility' 키나, 키가 하나뿐이라면 그 값을 쓴다고 가정.
            else if (parameters.Count > 0)
            {
                facilityName = parameters.Values.First();
            }
        }

        // 생성자 추가 (Parser에서 facilityName을 직접 넘겨줄 경우를 대비)
        public OnPath() { }
        public OnPath(string facilityName)
        {
            this.facilityName = facilityName;
        }

        // 최적화 단계(Optimization)에서 사용되는 페널티 계산
        public override float CalculatePenalty(LevelState state)
        {
            // 길 데이터가 없거나 해당 시설이 없으면 페널티 없음
            if (state.PathData == null || state.PathData.Count == 0) return 0f;
            if (!state.FacilityDict.TryGetValue(facilityName, out var facilities)) return 0f;

            float penalty = 0f;
            foreach (var fac in facilities)
            {
                Vector2Int pos = new Vector2Int(Mathf.RoundToInt(fac.position.x), Mathf.RoundToInt(fac.position.z));

                // "OnPath" 제약인데 실제로는 "Not On Path" (길 위에 있으면 안됨) 의도를 가진 경우
                // 사용자가 "No trees on path" -> "OnPath(tree)" 제약을 생성했다고 가정하면
                // 길 위에 있을 때 페널티를 부여해야 함.
                if (state.PathData.Contains(pos))
                {
                    penalty += 1000f; // 강력한 페널티 (길 위에 있지 마라!)
                }
            }
            return penalty;
        }
    }
}
