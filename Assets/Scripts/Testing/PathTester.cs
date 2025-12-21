using System;
using Core;
using UnityEngine;

namespace Testing
{
    public class PathTester : MonoBehaviour
    {
        [Range(0f, 1f)]
        [SerializeField] private float threshold;
        [SerializeField] private float scale;
        
        [SerializeField] private Renderer plainRenderer;
        [SerializeField] private Bounds bounds;
        
        private Path _path;

        private void Start()
        {
            RegeneratePath();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying) return;
            
            _path.Init(threshold, scale);
            plainRenderer.sharedMaterial.mainTexture = _path.GetNoiseTexture(bounds);
        }

        [ContextMenu("Regenerate Path")]
        private void RegeneratePath()
        {
            _path.Regenerate();
            plainRenderer.sharedMaterial.mainTexture = _path.GetNoiseTexture(bounds);
        }
    }
}