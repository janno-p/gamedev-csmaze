using System;
using System.Drawing;
using SdlDotNet.Core;
using SdlDotNet.Graphics;
using SdlDotNet.Input;

namespace CsMaze
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            Video.SetVideoMode(640, 480);
            Video.WindowCaption = "Hello World!";

            AddHandlers();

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
                Video.Screen.Fill(Color.CornflowerBlue);
                Video.Screen.Update();
            };
        }
    }
}