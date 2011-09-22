using System;
using SdlDotNet.Graphics.Sprites;
using SdlDotNet.Input;

namespace CsMaze
{
	public class Snake : Sprite
	{
		public int Pellets { get; set; }
		
		public Snake() : base(@"Resources\Character.png")
		{
			Pellets = 0;
		}
		
		public override void Update(SdlDotNet.Input.KeyboardEventArgs args)
		{
			base.Update(args);
			
			var moveX = 0;
			var moveY = 0;
			
			switch (args.Key)
			{
				case Key.RightArrow: moveX = 4; break;
				case Key.LeftArrow: moveX = -4; break;
				case Key.UpArrow: moveY = -4; break;
				case Key.DownArrow: moveY = 4; break;
			}
			
			this.X += moveX;
			this.Y += moveY;
		}
	}
}
