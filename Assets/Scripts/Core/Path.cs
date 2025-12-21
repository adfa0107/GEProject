using UnityEngine;

namespace Core
{
    public struct Path
    {
        private const int WIDTH = 1024;
        private const int HEIGHT = 1024;
        
        private float _xOffset;
        private float _zOffset;
        private float _pathThreshold;
        private float _scale;

        private Color _pathColor;
        private Color _groundColor;

        public void Init(float pathThreshold, float scale, int? seed = null)
        {
            if (seed.HasValue)
            {
                Random.InitState(seed.Value);
            }
            _pathThreshold = pathThreshold;
            _scale = scale;
            Regenerate();
        }

        public void Regenerate()
        {
            _xOffset = Random.Range(0f, 10000f);
            _zOffset = Random.Range(0f, 10000f);
        }

        public void SetColor(Color pColor, Color gColor)
        {
            _pathColor = pColor;
            _groundColor = gColor;
        }

        public bool IsOnPath(Vector3 position)
        {
            float noise = Mathf.PerlinNoise(position.x / _scale + _xOffset , position.z / _scale + _zOffset);
            return 1f - Mathf.Abs(noise * 2f - 1f) > _pathThreshold;
        }

        public Texture2D GetNoiseTexture(Bounds bounds)
        {
            Texture2D texture = new Texture2D(WIDTH, HEIGHT);
            texture.filterMode = FilterMode.Point;
            
            float xStep = bounds.size.x / WIDTH;
            float zStep = bounds.size.z / HEIGHT;

            for (int x = 0; x < WIDTH; x++)
            {
                for (int z = 0; z < HEIGHT; z++)
                {
                    float xCoord = bounds.min.x + x * xStep;
                    float zCoord = bounds.min.z + z * zStep;

                    if (IsOnPath(new Vector3(xCoord, 0f, zCoord)))
                    {
                        texture.SetPixel(x, z, _pathColor);
                    }
                    else
                    {
                        texture.SetPixel(x, z, _groundColor);
                    }
                }
            }
            
            texture.Apply();
            return texture;
        }
    }
}