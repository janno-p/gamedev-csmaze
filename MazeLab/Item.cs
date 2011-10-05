using SFML.Graphics;
using System.Drawing;

namespace MazeLab
{
    public class Item
    {
        private readonly Sprite sprite = new Sprite();
        
        private int width;
        private int height;
        
        public int X { get; set; }

        public int Y { get; set; }
        
        public int Width
        {
            get
            {
                if (width > 0)
                    return width;
                if (SourceRect.HasValue && SourceRect.Value.Width > 0)
                    return SourceRect.Value.Width;
                if (sprite.Texture != null)
                    return (int)sprite.Texture.Width;
                return 0;
            }
            set { width = value; }
        }
        
        public int Height
        {
            get
            {
                if (height > 0)
                    return height;
                if (SourceRect.HasValue && SourceRect.Value.Height > 0)
                    return SourceRect.Value.Height;
                if (sprite.Texture != null)
                    return (int)sprite.Texture.Height;
                return 0;
            }
            set { height = value; }
        }
        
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
            Render(target, new Point(X, Y));
        }
        
        public virtual void Render(RenderTarget target, Point position)
        {
            sprite.SubRect = new IntRect(0, 0, Width, Height);
            sprite.Position = new SFML.Window.Vector2f(position.X, position.Y);
            sprite.Width = Width;
            sprite.Height = Height;
            target.Draw(sprite);
        }
        
        public bool IntersectsWith(Item otherItem)
        {
            return otherItem.Rect.IntersectsWith(Rect);
        }
    }
}