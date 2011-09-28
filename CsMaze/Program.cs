using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

using SdlDotNet.Core;
using SdlDotNet.Graphics;
using SdlDotNet.Graphics.Sprites;
using SdlDotNet.Input;

namespace CsMaze
{
    public static class Program
    {
    	private static Snake snake;
    	private static readonly SpriteCollection snakeSprites = new SpriteCollection();
    	private static readonly SpriteCollection coinSprites = new SpriteCollection();
        private static readonly SpriteCollection wallSprites = new SpriteCollection();
    	private static SdlDotNet.Graphics.Font font;
    	
    	private static readonly Game game = new Game();
    	
        [STAThread]
        public static void Main()
        {
            Video.SetVideoMode(640, 480);
            Video.WindowCaption = "Hello World!";

            snake = new Snake();
            snakeSprites.Add(snake);
            snakeSprites.EnableTickEvent();
            snakeSprites.EnableKeyboardEvent();
            
            font = new SdlDotNet.Graphics.Font(@"Resources\CALIBRI.TTF", 36);
            
            game.LoadImages();
            snake.Surface = game.Images[BlockType.Character];
            snake.WallSprites = wallSprites;
            
            for (var y = 0; y < game.CurrentLevel.Layout.GetUpperBound(0); y++)
            	for (var x = 0; x < game.CurrentLevel.Layout.GetUpperBound(1); x++)
            		switch ((BlockType)game.CurrentLevel.Layout[y, x])
		            {
                        case BlockType.Character:
                            snake.Position = new Point(x * 32, y * 32);
		                    break;

            			case BlockType.Coin:
                            coinSprites.Add(new Sprite()
                            {
                                Surface = game.Images[BlockType.Coin],
                                Position = new Point(x * 32, y * 32),
                                Width = 32,
                                Height = 32
                            });
            				break;
                            
                        case BlockType.Wall:
		                    wallSprites.Add(new Sprite
		                    {
		                        Surface = game.Images[BlockType.Wall],
		                        Position = new Point(x * 32, y * 32),
		                        Width = 32,
		                        Height = 32,
		                    });
		                    break;
		            }	
            
            AddHandlers();

            Events.TargetFps = 30;
            Events.Run();
        }

        private static void AddHandlers()
        {
            Events.Quit += (sender, e) => Events.QuitApplication();

            Events.KeyboardDown += (sender, e) =>
            {
                if (e.Key == Key.Escape)
                    Events.QuitApplication();
            };

            Events.Tick += (sender, e) =>
            {
                Video.WindowCaption = snake.GetDirections();
            	snake.Pellets += coinSprites.IntersectsWith(snake).ForEach(c => c.Kill()).Count();
            	var textSurface = font.Render(string.Format("Pellets: {0}", snake.Pellets), Color.Red, true);
                Video.Screen.Fill(Color.CornflowerBlue);
                coinSprites.Draw(Video.Screen);
                wallSprites.Draw(Video.Screen);
                snakeSprites.Draw(Video.Screen);
                Video.Screen.Blit(textSurface, new Point((640 - textSurface.Width) / 2, 0));
                Video.Screen.Update();
            };
        }
    }
    
    public static class ListExtensions
    {
    	public static IEnumerable<T> ForEach<T>(this IEnumerable<T> enumerable, Action<T> action)
    	{
    		foreach (var item in enumerable)
    		{
    			action.Invoke(item);
    			yield return item;
    		}
    	}
    }
}