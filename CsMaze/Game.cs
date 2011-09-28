using System.Collections.Generic;
using SdlDotNet.Graphics;

namespace CsMaze
{
	public class Game
	{
		private readonly IDictionary<BlockType, Surface> images = new Dictionary<BlockType, Surface>();
		
		public IDictionary<BlockType, Surface> Images { get { return images; } }
		public ILevel CurrentLevel { get; private set; }
		
		public Game()
		{
			CurrentLevel = new Level1();
		}
		
		public void LoadImages()
		{
			images[BlockType.Character] = new Surface(@"Resources\Character.png").Convert();
			images[BlockType.Coin] = new Surface(@"Resources\Coin.png").Convert();
			images[BlockType.Wall] = new Surface(@"Resources\Wall.png").Convert();
		}
	}
}