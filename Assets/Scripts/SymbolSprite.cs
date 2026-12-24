using UnityEngine;

public class SymbolSprite : MonoBehaviour
{
    public string[] pattern;
    public Color symbolColor = Color.white;

    void Start()
    {
        int height = pattern.Length;
        int width = pattern[0].Length;
        Texture2D texture = new Texture2D(width, height);
        Color transparent = new Color(0, 0, 0, 0);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char c = pattern[height - 1 - y][x];
                texture.SetPixel(x, y, c == '1' ? symbolColor : transparent);
            }
        }

        texture.Apply();
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), height);
        GetComponent<SpriteRenderer>().sprite = sprite;
    }
}
