using UnityEngine;
using UnityEngine.UI;

namespace Shatter.UI
{
    public class GradientBackgroundGenerator : MonoBehaviour
    {
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color startColor = new Color(0.96f, 0.90f, 0.83f, 1); // Warm beige #F5E6D3
        [SerializeField] private Color endColor = new Color(0.42f, 0.30f, 0.53f, 1);   // Soft purple #6B4C87
        [SerializeField] private Vector2 gradientResolution = new Vector2(1920, 1080);

        private void Start()
        {
            GenerateGradientTexture();
        }

        private void GenerateGradientTexture()
        {
            // Crear textura de 1920x1080
            Texture2D gradientTex = new Texture2D((int)gradientResolution.x, (int)gradientResolution.y, TextureFormat.RGBA32, false);
            gradientTex.filterMode = FilterMode.Bilinear;

            // Llenar la textura con gradiente (de arriba a abajo)
            for (int y = 0; y < gradientTex.height; y++)
            {
                // t = 0 en la parte superior (beige), t = 1 en la parte inferior (púrpura)
                float t = (float)y / gradientTex.height;
                Color lerpColor = Color.Lerp(startColor, endColor, t);

                for (int x = 0; x < gradientTex.width; x++)
                {
                    gradientTex.SetPixel(x, y, lerpColor);
                }
            }

            // Aplicar los cambios a la textura
            gradientTex.Apply();
            gradientTex.name = "MenuGradientBG";

            // Crear sprite desde la textura
            Sprite gradientSprite = Sprite.Create(
                gradientTex,
                new Rect(0, 0, gradientTex.width, gradientTex.height),
                Vector2.one * 0.5f,  // Pivot en el centro
                100  // Pixels per unit
            );

            // Asignar el sprite a la Image
            backgroundImage.sprite = gradientSprite;
            backgroundImage.SetNativeSize();
        }
    }
}