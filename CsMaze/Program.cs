using System;
using System.Reflection;

namespace CsMaze
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            const string titleFormat = "CsMaze v{0}";
            const int windowWidth = 640;
            const int windowHeight = 480;

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            var windowTitle = string.Format(titleFormat, version);

            using (var game = new Game.Game(windowTitle, windowWidth, windowHeight))
                game.Run();
        }
    }
}