using System.Drawing;
using SdlDotNet.Graphics;
using SdlDotNet.Graphics.Sprites;

namespace CsMaze.Game
{
    public class GameObject
    {
        public Sprite Sprite { get; set; }
        
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public Rectangle Rect { get { return new Rectangle(X, Y, Width, Height); } }

        public GameObject(Surface surface)
        {
            Sprite = new Sprite(surface);
            Width = Sprite.Width;
            Height = Sprite.Height;
        }
    }
}