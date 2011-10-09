using System.Drawing;
using SdlDotNet.Graphics;
using SdlDotNet.Graphics.Sprites;
using Font = SdlDotNet.Graphics.Font;

namespace CsMaze.Game
{
    public class Camera
    {
        private static Font font;

        public Point Position { get; set; }

        public Camera()
        {
            font = new Font(@"Resources\CALIBRI.TTF", 36);
        }

        public void Render(Level1 level)
        {
            Video.Screen.Fill(Color.CornflowerBlue);

            foreach (var sprite in level.CoinSprites.IntersectsWith(level.Character))
            {
                sprite.Kill();
                level.Points++;
            }

            var textSurface = font.Render(string.Format("Pellets: {0}", level.Points), Color.Red, true);
            level.CoinSprites.Draw(Video.Screen);
            level.WallSprites.Draw(Video.Screen);
            //level.CharacternakeSprites.Draw(Video.Screen);

            Video.Screen.Blit(level.Character);

            Video.Screen.Blit(textSurface, new Point((640 - textSurface.Width) / 2, 0));
            Video.Screen.Update();
        }

        public void Follow(Sprite character)
        {
            Position = new Point(character.X - Video.Screen.Width / 2, character.Y - Video.Screen.Height / 2);
        }
    }
}