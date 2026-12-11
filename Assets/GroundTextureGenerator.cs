using System.IO;
using UnityEngine;

public class GroundTextureGenerator : MonoBehaviour
{
    [SerializeField] int width = 256;
    [SerializeField] int height = 256;

    [SerializeField] float scale = 20f;

    [SerializeField] Color baseColour;

    float offsetX = 100f, offsetY = 100f;

    [SerializeField] float tiling = 20;


    [SerializeField] bool saveTexture;
    private void Start()
    {
        GenerateTerrain();
    }

    Texture2D GetTexture()
    {
        Texture2D texture = new Texture2D(width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Color colour1 = CalculateColour(x, y);
                texture.SetPixel(x, y, colour1);
            }
        }
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.Apply();
        return texture;
    }

    Color CalculateColour(int x, int y)
    {
        float xCoord = (float)x / width * scale + offsetX;
        float yCoord = (float)y / height * scale + offsetY;

        float sample = Mathf.PerlinNoise(xCoord, yCoord);
        if (sample > 1)
        {
            sample = 1;
        }

        Color colour = new Color(Mathf.Clamp(sample * baseColour.r, 0.25f, .75f), Mathf.Clamp(sample * baseColour.g, 0.25f, 0.75f), Mathf.Clamp(sample * baseColour.b, 0.25f, 0.75f));

        float brightness = Mathf.Lerp(0.6f, 1.2f, sample);
        return baseColour * brightness;
    }

    public void GenerateTerrain()
    {
        offsetX = Random.Range(-99f, 99f);
        offsetY = Random.Range(-99f, 99f);
        Renderer renderer = GetComponent<Renderer>();
        renderer.sharedMaterial.mainTexture = GetTexture();
        renderer.sharedMaterial.mainTextureScale = new Vector2(tiling, tiling);
    }

    private void OnValidate()
    {
        if (saveTexture) SaveTexture();
    }

    void SaveTexture()
    {
        saveTexture = false;
        Texture2D texture = GetTexture();
        byte[] bytes = texture.EncodeToPNG();
        File.WriteAllBytes(Path.Combine(Application.dataPath, "EnemyTexture.png"), bytes);
    }

}
