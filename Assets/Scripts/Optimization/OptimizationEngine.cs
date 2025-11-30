//#define LOG_INIT_LEVEL_STATE

using System.Collections;
using System.Collections.Generic;
using Core;
using GLDL;
using GLDL.Constraints;
using UnityEngine;

namespace Optimization
{
    /// <summary>
    /// 최적화 알고리즘의 기본 클래스
    /// </summary>
    public abstract class OptimizationEngine : MonoBehaviour
    {
        [SerializeField] protected MetricWeight metricWeight;
        [SerializeField] protected int maxOptimizationIterations = 10000;
        [SerializeField] protected int maxIterationsPerFrame = 200;

        /// <summary>
        /// 주어진 초기 상태를 최적화하는 코루틴을 실행합니다.
        /// </summary>
        /// <param name="state">초기 레벨 상태</param>
        /// <param name="bounds"></param>
        /// <param name="constraints"></param>
        /// <param name="bestState"></param>
        public abstract IEnumerator Optimize(LevelState state, LevelStateMemory bestState);
    }
}
