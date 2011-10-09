using System.Collections.Generic;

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
            Character = new Snake(game.Images[BlockType.Character]) { WallObjects = WallObjects };

            for (var y = 0; y < layout.GetUpperBound(0); y++)
                for (var x = 0; x < layout.GetUpperBound(1); x++)
                    switch ((BlockType)layout[y, x])
                    {
                        case BlockType.Character:
                            Character.X = x * 32;
                            Character.Y = y * 32;
                            break;

                        case BlockType.Coin:
                            coinObjects.Add(new GameObject(game.Images[BlockType.Coin]) { X = x * 32, Y = y * 32, Width = 32, Height = 32 });
                            break;

                        case BlockType.Wall:
                            wallObjects.Add(new GameObject(game.Images[BlockType.Wall]) { X = x * 32, Y = y * 32, Width = 32, Height = 32 });
                            break;
                    }
        }

        public Snake Character { get; private set; }

        public IList<GameObject> CoinObjects { get { return coinObjects; } }
        public IList<GameObject> WallObjects { get { return wallObjects; } }

        private readonly IList<GameObject> coinObjects = new List<GameObject>();
        private readonly IList<GameObject> wallObjects = new List<GameObject>();

        public int Points { get; set; }
	}
}