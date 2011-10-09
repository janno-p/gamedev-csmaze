using SdlDotNet.Graphics.Sprites;

namespace CsMaze
{
    public class GameObject
    {
        public Sprite Sprite { get; set; }

        public GameObject(Sprite sprite)
        {
            Sprite = sprite;
        }
    }
}