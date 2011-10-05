using System.Collections.Generic;
using SFML.Graphics;
using System.IO;
using System.Drawing;
using Color = SFML.Graphics.Color;
using Font = SFML.Graphics.Font;

namespace MazeLab
{
	public class Game
	{
		private readonly IDictionary<BlockType, Texture> images = new Dictionary<BlockType, Texture>();
		
		public IDictionary<BlockType, Texture> Images { get { return images; } }
		
		public RenderWindow Screen { get; private set; }
        
        private Font font;
		
		public Game(RenderWindow screen)
		{
			Screen = screen;
            Initialize();
		}
		
		private void LoadImages()
		{
			images[BlockType.Character] = new Texture(Path.Combine("Resources", "Character.png"));
			images[BlockType.Coin] = new Texture(Path.Combine("Resources", "Coin.png"));
			images[BlockType.Wall] = new Texture(Path.Combine("Resources", "Wall.png"));
            
            font = new Font(Path.Combine("Resources", "CALIBRI.TTF"));
		}
        
        //private readonly IList<Sprite> coinSprites = new List<Sprite>();
		
		public void Update()
		{
            Screen.SetTitle(Character.GetDirections());
            
            for (int i = Coins.Count - 1; i >= 0; i--)
                if (Coins[i].IntersectsWith(Character))
                {
                    Character.CoinCount++;
                    Coins.RemoveAt(i);
                }
            
            foreach (var coin in Coins)
                coin.Render(Screen);
            foreach (var wall in Walls)
                wall.Render(Screen);
            Character.Render(Screen);
            
            var text = new Text(string.Format("Coins collected: {0}\0", Character.CoinCount), font, 30);
            text.Position = new SFML.Window.Vector2f((Screen.Width - text.GetRect().Width) / 2, 0.0f);
            text.BlendMode = BlendMode.Alpha;
            text.Color = Color.Red;
            Screen.Draw(text);
		}
        
        private Snake Character { get; set; }
        private IList<Item> Coins { get; set; }
        private IList<Item> Walls { get; set; }
        
        private void Initialize()
        {
            LoadImages();
            
            Character = new Snake();
            Character.Texture = images[BlockType.Character];
            // EnableTickEvent
            // EnableKeyboardEvent
            // WallSprites
            
            Coins = new List<Item>();
            Walls = new List<Item>();
            
            var level = new Level();
            for (var y = 0; y < level.Layout.GetUpperBound(0); y++)
                for (var x = 0; x < level.Layout.GetUpperBound(1); x++)
                    switch ((BlockType)level.Layout[y, x])
                    {
                        case BlockType.Character:
                            Character.Position = new Point(x * 32, y * 32);
                            break;
                    
                        case BlockType.Coin:
                            Coins.Add(new Item(images[BlockType.Coin]) { Position = new Point(x * 32, y * 32) });
                            break;
                    
                        case BlockType.Wall:
                            Walls.Add(new Item(images[BlockType.Wall]) { Position = new Point(x * 32, y * 32) });
                            break;
                    }
        }
	}
}