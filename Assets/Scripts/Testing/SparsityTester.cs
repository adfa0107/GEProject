using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Optimization.SparsityMetric;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

namespace Testing
{
    public class SparsityTester : MonoBehaviour
    {
        [Header("Test Options")]
        [SerializeField] private GameObject baseObject;
        [SerializeField] private int objectCount;
        [SerializeField] private Bounds bounds;
        [SerializeField] private float gridResolution;
        [SerializeField] private int repeatCount;
        [SerializeField] private int deleteIndex;
        
        [Space(10)]
        [Header("Random")]
        [SerializeField] private int randomSeed;
        [SerializeField] private bool useRandomSeed;
        
        [Space(10)]
        [Header("Debug")]
        [SerializeField] private bool debugMode;
        [Header("Delaunay Triangulation")]
        [SerializeField] private Color triangleColor = Color.green;
        [SerializeField] private Color circleColor = Color.yellow;
        [SerializeField] private Color badCircleColor = Color.red;
        [SerializeField] private Color maxCircleColor = Color.cyan;
        [Header("Grid Point")] 
        [SerializeField] private Color maxGirdCircle = Color.magenta;
        
        private readonly List<GameObject> _objects = new List<GameObject>();
        private readonly DelaunayTriangulation _triangulation = new DelaunayTriangulation();
        private readonly GridPoint _girdPoint = new GridPoint();

        private void Start()
        {
            if (useRandomSeed)
            {
                Random.InitState(randomSeed);
            }
            
            for (int i = 0; i < objectCount; i++)
            {
                GameObject @object = Instantiate(baseObject);
                @object.SetActive(true);
                @object.name = i.ToString();
                _objects.Add(@object);
            }
            
            _triangulation.Initialize(bounds);
        }

        private void Update()
        {
            if (debugMode)
            {
                _triangulation.DebugDraw(triangleColor, circleColor, badCircleColor, maxCircleColor, Time.deltaTime);
                _girdPoint.DebugDraw(maxGirdCircle, Time.deltaTime);
            }
        }

        [ContextMenu("Randomize Positions")]
        private void RandomizePositions()
        {
            foreach (GameObject @object in _objects)
            {
                @object.transform.position = new Vector3(
                    Random.Range(bounds.min.x, bounds.max.x),
                    0,
                    Random.Range(bounds.min.z, bounds.max.z)
                    );
            }
        }

        [ContextMenu("Calculate Delaunay Triangulation")]
        private (float sqrDistance, long ticks) CalculateDelaunayTriangulation()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            float sqrDistance = _triangulation.GetMaxRadius(_objects);
            stopwatch.Stop();
            
            return (sqrDistance, stopwatch.ElapsedTicks);
        }

        [ContextMenu("Calculate Grid Points")]
        private (float sqrDistance, long ticks) CalculateGridPoint()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            float sqrDistance = _girdPoint.Initialize(_objects, bounds, gridResolution);
            stopwatch.Stop();

            return (sqrDistance, stopwatch.ElapsedTicks);
        }

        [ContextMenu("Reset Delaunay")]
        private void ResetDelaunay()
        {
            _triangulation.Reset();
        }
        
        [ContextMenu("Calculate")]
        private void Calculate()
        {
            ResetDelaunay();
            RandomizePositions();
            (float delaunaySqrDistance, long delaunayTicks) = CalculateDelaunayTriangulation();
            (float girdPointSqrDistance, long girdPointTicks) = CalculateGridPoint();
            
            Debug.Log($"[Delaunay Triangulation] Result: {Mathf.Sqrt(delaunaySqrDistance)}, Ticks: {delaunayTicks}");
            Debug.Log($"[Grid Point] Result: {Mathf.Sqrt(girdPointSqrDistance)}, Ticks: {girdPointTicks}");
        }

        [ContextMenu("Find GirdPoint Win Iteration")]
        private void FindGirdPointWinIteration()
        {
            float delaunaySqrDistance = 1f, gridPointSqrDistance = 0f;
            long delaunayTicks = 0, gridPointTicks = 0;
            int i = 0;

            while (delaunaySqrDistance > gridPointSqrDistance && i < 1000)
            {
                i++;
                ResetDelaunay();
                RandomizePositions();
                (delaunaySqrDistance, delaunayTicks) = CalculateDelaunayTriangulation();
                (gridPointSqrDistance, gridPointTicks) = CalculateGridPoint();
            }

            if (i == 1000)
            {
                Debug.Log("No Gird Point Win Iteration in 1000 Iterations");
            }
            else
            {
                Debug.Log($"[Delaunay Triangulation] Result: {Mathf.Sqrt(delaunaySqrDistance)}, Ticks: {delaunayTicks}");
                Debug.Log($"[Grid Point] Result: {Mathf.Sqrt(gridPointSqrDistance)}, Ticks: {gridPointTicks}");
            }
        }

        [ContextMenu("Repeat Calculate")]
        private void RepeatCalculate()
        {
            List<(int, float)> gridPointWinIterations = new List<(int, float)>();
            float sum = 0f;
            long totalDelaunayTicks = 0;
            long totlaGridPointTicks = 0;
            
            for (int i = 1; i <= repeatCount; i++)
            {
                ResetDelaunay();
                RandomizePositions();
                (float delaunaySqrDistance, long delaunayTicks) = CalculateDelaunayTriangulation();
                (float girdPointSqrDistance, long girdPointTicks) = CalculateGridPoint();
                
                totalDelaunayTicks += delaunayTicks;
                totlaGridPointTicks += girdPointTicks;
                
                //Debug.Log($"Iteration#{i}");
                //Debug.Log($"[Delaunay Triangulation] Result: {Mathf.Sqrt(delaunaySqrDistance)}, Ticks: {delaunayTicks}");
                //Debug.Log($"[Grid Point] Result: {Mathf.Sqrt(girdPointSqrDistance)}, Ticks: {girdPointTicks}");
                if (girdPointSqrDistance > delaunaySqrDistance)
                {
                    float diff = Mathf.Sqrt(girdPointSqrDistance) - Mathf.Sqrt(delaunaySqrDistance);
                    gridPointWinIterations.Add((i, diff));
                    sum += diff;
                }
            }
            
            StringBuilder result = new StringBuilder();
            
            result.AppendLine($"Average Delaunay Triangulation Ticks: {(double)totalDelaunayTicks / repeatCount}, Avg Grid Point Ticks: {(double)totlaGridPointTicks / repeatCount}");
            result.AppendLine($"Grid Point Win Iteration {gridPointWinIterations.Count}/{repeatCount} with Average Diff {sum / gridPointWinIterations.Count}");

            foreach ((int i, float diff) in gridPointWinIterations)
            {
                result.Append($"#{i} diff: {diff}, ");
            }
            
            Debug.Log(result);
        }
    }
}