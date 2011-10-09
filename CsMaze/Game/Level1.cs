using System.Drawing;
using SdlDotNet.Graphics.Sprites;

namespace CsMaze.Game
{
	public class Level1 : ILevel
	{
		private readonly int[,] layout = new[,]
		{
			{ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, },
			{ 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, },
			{ 0, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 0, },
			{ 0, 2, 3, 3, 3, 3, 3, 3, 3, 3, 2, 3, 3, 3, 3, 3, 3, 3, 3, 2, 0, },
			{ 0, 2, 3, 2, 2, 3, 2, 2, 2, 3, 2, 3, 2, 2, 2, 3, 2, 2, 3, 2, 0, },
			{ 0, 2, 3, 1, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 2, 0, },
			{ 0, 2, 3, 2, 2, 3, 2, 3, 2, 2, 2, 2, 2, 3, 2, 3, 2, 2, 3, 2, 0, },
			{ 0, 2, 3, 3, 3, 3, 2, 3, 3, 3, 2, 3, 3, 3, 2, 3, 3, 3, 3, 2, 0, },
			{ 0, 2, 2, 2, 2, 3, 2, 2, 2, 3, 2, 3, 2, 2, 2, 3, 2, 2, 2, 2, 0, },
			{ 0, 2, 2, 2, 2, 3, 2, 3, 3, 3, 3, 3, 3, 3, 2, 3, 2, 2, 2, 2, 0, },
			{ 0, 2, 2, 2, 2, 3, 2, 3, 2, 2, 2, 2, 2, 3, 2, 3, 2, 2, 2, 2, 0, },
			{ 0, 2, 3, 3, 3, 3, 3, 3, 2, 3, 3, 3, 2, 3, 3, 3, 3, 3, 3, 2, 0, },
			{ 0, 2, 2, 2, 2, 3, 2, 3, 2, 2, 2, 2, 2, 3, 2, 3, 2, 2, 2, 2, 0, },
			{ 0, 2, 2, 2, 2, 3, 2, 3, 3, 3, 3, 3, 3, 3, 2, 3, 2, 2, 2, 2, 0, },
			{ 0, 2, 2, 2, 2, 3, 2, 3, 2, 2, 2, 2, 2, 3, 2, 3, 2, 2, 2, 2, 0, },
			{ 0, 2, 3, 3, 3, 3, 3, 3, 3, 3, 2, 3, 3, 3, 3, 3, 3, 3, 3, 2, 0, },
			{ 0, 2, 3, 2, 2, 3, 2, 2, 2, 3, 2, 3, 2, 2, 2, 3, 2, 2, 3, 2, 0, },
			{ 0, 2, 3, 3, 2, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 2, 3, 3, 2, 0, },
			{ 0, 2, 2, 3, 2, 3, 2, 3, 2, 2, 2, 2, 2, 3, 2, 3, 2, 3, 2, 2, 0, },
			{ 0, 2, 3, 3, 3, 3, 2, 3, 3, 3, 2, 3, 3, 3, 2, 3, 3, 3, 3, 2, 0, },
			{ 0, 2, 3, 2, 2, 2, 2, 2, 2, 3, 2, 3, 2, 2, 2, 2, 2, 2, 3, 2, 0, },
			{ 0, 2, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 2, 0, },
			{ 0, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 0, },
		};
		
        public Level1(Game game)
        {
            Character = new Snake { Surface = game.Images[BlockType.Character], WallSprites = WallSprites };

            snakeSprites.Add(Character);
            snakeSprites.EnableTickEvent();
            snakeSprites.EnableKeyboardEvent();

            for (var y = 0; y < layout.GetUpperBound(0); y++)
                for (var x = 0; x < layout.GetUpperBound(1); x++)
                    switch ((BlockType)layout[y, x])
                    {
                        case BlockType.Character:
                            Character.Position = new Point(x * 32, y * 32);
                            break;

                        case BlockType.Coin:
                            CoinSprites.Add(new Sprite
                            {
                                Surface = game.Images[BlockType.Coin],
                                Position = new Point(x * 32, y * 32),
                                Width = 32,
                                Height = 32
                            });
                            break;

                        case BlockType.Wall:
                            WallSprites.Add(new Sprite
                            {
                                Surface = game.Images[BlockType.Wall],
                                Position = new Point(x * 32, y * 32),
                                Width = 32,
                                Height = 32,
                            });
                            break;
                    }
        }

        public Sprite Character { get; private set; }

        public SpriteCollection CoinSprites { get { return coinSprites; } }
        public SpriteCollection WallSprites { get { return wallSprites; } }

        private readonly SpriteCollection snakeSprites = new SpriteCollection();
        private readonly SpriteCollection coinSprites = new SpriteCollection();
        private readonly SpriteCollection wallSprites = new SpriteCollection();

        public int Points { get; set; }
	}
}