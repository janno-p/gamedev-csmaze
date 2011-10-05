using SFML.Graphics;
using System.Drawing;

namespace MazeLab
{
	public class Camera
	{
		private readonly Size viewSize;
		
		public int X { get; private set; }
		public int Y { get; private set; }
		
		public Camera(Size viewSize)
		{
			this.viewSize = viewSize;
		}
		
		public void Follow(Drawable drawable)
		{
			X = (int)drawable.Position.X - viewSize.Width / 2;
			Y = (int)drawable.Position.Y - viewSize.Height / 2;
		}
	}
}