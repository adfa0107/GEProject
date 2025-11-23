using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Optimization.SparsityMetric;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Serialization;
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
        
        [Space(10)]
        [Header("Random")]
        [SerializeField] private int randomSeed;
        [SerializeField] private bool useRandomSeed;
        
        [Space(10)]
        [Header("Debug")]
        [SerializeField] private bool debugMode;
        [Header("Delaunay Triangulation")]
        [SerializeField] private Color triangle = Color.green;
        [SerializeField] private Color circle = Color.yellow;
        [SerializeField] private Color badCircle = Color.red;
        [SerializeField] private Color maxCircle = Color.cyan;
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
                _objects.Add(@object);
            }
        }

        private void Update()
        {
            if (debugMode)
            {
                _triangulation.DebugDraw(triangle, circle, badCircle, maxCircle, Time.deltaTime);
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

        [ContextMenu("Initialize Delaunay")]
        private void InitializeDelaunay()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            float sqrDistance = _triangulation.Initialize(_objects, bounds);
            stopwatch.Stop();
            
            Debug.Log($"[Delaunay Triangulation] {Mathf.Sqrt(sqrDistance)} Distance with {stopwatch.ElapsedTicks} ticks");
        }

        [ContextMenu("Initialize Grid Point")]
        private void InitializeGridPoint()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            float sqrDistance = _girdPoint.Initialize(_objects, bounds, gridResolution);
            stopwatch.Stop();
            
            Debug.Log($"[GridPoint] {Mathf.Sqrt(sqrDistance)} Distance with {stopwatch.ElapsedTicks} ticks");
        }

        [ContextMenu("Reset Delaunay")]
        private void ResetDelaunay()
        {
            _triangulation.Reset();
        }

        [ContextMenu("Repeat Generation")]
        private void RepeatGeneration()
        {
            for (int i = 0; i < repeatCount; i++)
            {
                Generation();
            }
        }
        
        [ContextMenu("Generation")]
        private void Generation()
        {
            RandomizePositions();
            InitializeDelaunay();
            InitializeGridPoint();
            ResetDelaunay();
        }
    }
}