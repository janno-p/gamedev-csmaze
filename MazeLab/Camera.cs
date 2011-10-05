using SFML.Graphics;
using System.Drawing;

namespace MazeLab
{
	public class Camera
	{
		private readonly RenderTarget target;
		
		public int X { get; private set; }

        public int Y { get; private set; }
        
        public int Count { get; private set; }
		
		public Camera(RenderTarget target)
        {
			this.target = target;
		}
		
		public void Follow(Item item)
        {
            X = item.X - (int)target.Width / 2;
            Y = item.Y - (int)target.Height / 2;
        }
        
        public void Render(Item item)
        {
            var position = new Point(item.X - X, item.Y - Y);
            if (position.X > target.Width || position.X + item.Width < 0)
                return;
            if (position.Y > target.Height || position.Y + item.Height < 0)
                return;
            item.Render(target, position);
            Count++;
        }
        
        public void ResetCount()
        {
            Count = 0;
        }
	}
}