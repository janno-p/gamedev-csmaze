using System.Collections.Generic;
using SFML.Graphics;
using System.IO;
using System.Drawing;
using Color = SFML.Graphics.Color;
using Font = SFML.Graphics.Font;
using SFML.Window;

namespace MazeLab
{
	public class Game
	{
		private readonly IDictionary<BlockType, Texture> images = new Dictionary<BlockType, Texture>();
		
		public IDictionary<BlockType, Texture> Images { get { return images; } }
		
		public RenderWindow Screen { get; private set; }
        
        private Font font;
        
        private Camera Camera { get; set; }
		
		public Game(RenderWindow screen)
        {
            Screen = screen;
            
            Camera = new Camera(Screen);
            
            Initialize();
            
            Screen.KeyPressed += Character.OnKeyPressed;
            Screen.KeyReleased += Character.OnKeyReleased;
		}
		
		private void LoadImages()
		{
			images[BlockType.Character] = new Texture(Path.Combine("Resources", "Character.png"));
			images[BlockType.Coin] = new Texture(Path.Combine("Resources", "Coin.png"));
			images[BlockType.Wall] = new Texture(Path.Combine("Resources", "Wall.png"));
            
            font = new Font(Path.Combine("Resources", "CALIBRI.TTF"));
		}
        
		public void Update()
        {
            Screen.SetTitle(Character.GetDirections());
            
            Character.Update();
            Camera.Follow(Character);
            
            for (int i = Coins.Count - 1; i >= 0; i--)
                if (Coins[i].IntersectsWith(Character))
                {
                    Character.CoinCount++;
                    Coins.RemoveAt(i);
                }
            
            Camera.ResetCount();
            foreach (var coin in Coins)
                Camera.Render(coin);
            foreach (var wall in Walls)
                Camera.Render(wall);
            Camera.Render(Character);
            
            var text = new Text(string.Format("Coins collected: {0}\0", Character.CoinCount), font, 30);
            text.Position = new SFML.Window.Vector2f((Screen.Width - text.GetRect().Width) / 2, 0.0f);
            text.BlendMode = BlendMode.Alpha;
            text.Color = Color.Red;
            
            Screen.Draw(text);
            
            text.DisplayedString = string.Format("Objects displayed: {0}\0", Camera.Count);
            text.Position = new SFML.Window.Vector2f((Screen.Width - text.GetRect().Width) / 2, text.GetRect().Height);
            
            Screen.Draw(text);
        }
        
        private Snake Character { get; set; }
        private IList<Item> Coins { get; set; }
        private IList<Item> Walls { get; set; }
        
        private void Initialize()
        {
            LoadImages();
            
            Coins = new List<Item>();
            Walls = new List<Item>();
            
            Character = new Snake { Walls = Walls };
            Character.Texture = images[BlockType.Character];
            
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