using UnityEngine;

namespace Code.Roguelike
{
    public class NoiseGenerate : MonoBehaviour
    {
        [SerializeField] private int w;
        [SerializeField] private int h;
        [SerializeField] private Vector2 org;
        [SerializeField] private float rangeStart;
        [SerializeField] private float scale;
        [SerializeField] private float seed;

        [SerializeField] private Renderer rend;

        private Texture2D noiseTex;
        private Color[] pix;

        private void OnValidate()
        {
            if (rend == null)
                return;
            noiseTex = new Texture2D(w, h);
            pix = new Color[noiseTex.width * noiseTex.height];
            rend.material.mainTexture = noiseTex;

            int i = 0;
            foreach (var s in CalcNoise())
            {
                pix[i++] = new Color(s, s, s);
            }

            noiseTex.SetPixels(pix);
            noiseTex.Apply();
        }

        private void Awake()
        {
            seed = Random.Range(0.1f, 2.1f);
        }

        public float[] CalcNoise()
        {
            var noise = new float[w * h];
            for (float y = 0f; y < h; y++)
            for (float x = 0f; x < w; x++)
                noise[(int)y * w + (int)x] = GetCalcNoise(new(x, y));

            return noise;
        }

        public float GetCalcNoise(Vector2 pos)
        {
            if (Vector2.Distance(pos, Vector2.zero) <= rangeStart)
                return 0f;
            var xCoord = org.x + seed + pos.x / w * scale;
            var yCoord = org.y + seed + pos.y / h * scale;
            return Mathf.PerlinNoise(xCoord, yCoord);
        }
    }
}