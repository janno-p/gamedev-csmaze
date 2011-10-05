using SFML.Graphics;
using System.Drawing;

namespace MazeLab
{
    public class Item
    {
        private readonly Sprite sprite = new Sprite();
        
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        
        public Texture Texture { get { return sprite.Texture; } set { sprite.Texture = value; } }
        public Rectangle? SourceRect { get; set; }
        
        public Point Position
        {
            get { return new Point(X, Y); }
            set
            {
                X = value.X;
                Y = value.Y;
            }
        }
        
        public Size Size
        {
            get { return new Size(Width, Height); }
            set
            {
                Width = value.Width;
                Height = value.Height;
            }
        }
        
        public Rectangle Rect
        {
            get { return new Rectangle(X, Y, Width, Height); }
            set
            {
                Position = value.Location;
                Size = value.Size;
            }
        }
        
        public Item() : this(null, null) {}
        
        public Item(Texture texture) : this(texture, null) {}
        
        public Item(Texture texture, Rectangle? sourceRect)
        {
            sprite.Texture = texture;
            SourceRect = sourceRect;
        }
        
        public virtual void Render(RenderTarget target)
        {
            sprite.SubRect = new IntRect(0, 0, Width == 0 ? (int)sprite.Texture.Width : Height, Height == 0 ? (int)sprite.Texture.Height : Height);
            sprite.Position = new SFML.Window.Vector2f(X, Y);
            sprite.Width = Width == 0 ? sprite.SubRect.Width : Width;
            sprite.Height = Height == 0 ? sprite.SubRect.Height : Height;
            target.Draw(sprite);
        }
        
        public bool IntersectsWith(Item otherItem)
        {
            return this.Rect.IntersectsWith(otherItem.Rect);
        }
    }
}