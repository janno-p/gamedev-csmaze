using SFML.Graphics;
using SFML.Window;

namespace MazeLab
{
	public static class Program
	{
		public static void Main()
		{
			var window = new RenderWindow(new VideoMode(640, 480), "Hello World!");
			
			window.Closed += delegate
			{
				window.Close();
			};
			
			window.KeyPressed += delegate(object sender, KeyEventArgs e)
			{
				if (e.Code == Keyboard.Key.Escape)
					window.Close();
			};
			
            var game = new Game(window);
            
			while (window.IsOpened())
			{
				window.DispatchEvents();
				
				window.Clear(Color.Magenta);
                
                game.Update();
                
				window.Display();
			}
            
            /*
            
            
            AddHandlers();

            Events.TargetFps = 30;
            Events.Run();*/
		}
	}
}