using System.Collections;
using System.Collections.Generic;
using GLDL;
using UnityEngine;

namespace Optimization
{
    /// <summary>
    /// 최적화 알고리즘의 기본 클래스
    /// </summary>
    public abstract class OptimizationEngine : MonoBehaviour
    {
        [SerializeField] protected MetricCalculator metricCalculator;
        [SerializeField] protected int maxOptimizationIterations = 10000;

        /// <summary>
        /// 주어진 초기 상태를 최적화하는 코루틴을 실행합니다.
        /// </summary>
        /// <param name="initialState">초기 레벨 상태</param>
        /// <param name="constraints">GLDL 제약조건 리스트</param>
        /// <param name="onComplete">최적화 완료 시 최적화된 상태를 반환하는 콜백</param>
        public abstract IEnumerator Optimize(LevelStateLegacy initialState, List<Constraint> constraints, System.Action<LevelStateLegacy> onComplete);
    }
}
