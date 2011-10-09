using System;
using System.Collections.Generic;
using System.IO;
using SdlDotNet.Core;
using SdlDotNet.Graphics;
using SdlDotNet.Input;

namespace CsMaze.Game
{
	public class Game : IDisposable
	{
		private readonly IDictionary<BlockType, Surface> images = new Dictionary<BlockType, Surface>();
		
        private readonly Camera camera = new Camera();

		public IDictionary<BlockType, Surface> Images { get { return images; } }
		public Level1 CurrentLevel { get; private set; }
		
		public Game(string title, int width, int height)
		{
		    Video.SetVideoMode(width, height);//, false, false, true, true);
            Video.WindowCaption = title;

		    LoadImages();

			CurrentLevel = new Level1(this);
		}

        public void Dispose()
        {
            
        }

        public void Run()
        {
            Events.KeyboardDown += (sender, e) =>
            {
                if (e.Key == Key.Escape)
                    Events.QuitApplication();
            };

            Events.Quit += delegate { Events.QuitApplication(); };
            Events.Tick += delegate { DrawFrame(); };

            Events.TargetFps = 30;
            Events.Run();
        }
		
		private void LoadImages()
		{
			images[BlockType.Character] = new Surface(Path.Combine("Resources", "Character.png"));
			images[BlockType.Coin] = new Surface(Path.Combine("Resources", "Coin.png"));
			images[BlockType.Wall] = new Surface(Path.Combine("Resources", "Wall.png"));
		}

        private void DrawFrame()
        {
            camera.Render(CurrentLevel);
            camera.Follow(CurrentLevel.Character);
        }
	}
}