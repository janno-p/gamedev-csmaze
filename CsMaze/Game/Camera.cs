using System.Drawing;
using System.IO;
using System.Linq;
using SdlDotNet.Core;
using SdlDotNet.Graphics;
using SdlDotNet.Graphics.Sprites;
using Font = SdlDotNet.Graphics.Font;

namespace CsMaze.Game
{
    public class Camera
    {
        private static Font font;

        public Point Position { get; set; }
        public Rectangle Rect { get; private set; }

        public Camera()
        {
            font = new Font(Path.Combine("Resources", "CALIBRI.TTF"), 36);
        }

        public void Render(Level1 level)
        {
            Video.Screen.Fill(Color.CornflowerBlue);

            var displayedObjects = new SpriteCollection();
            for (var i = level.CoinObjects.Count - 1; i >= 0; i--)
            {
                if (level.CoinObjects[i].Rect.IntersectsWith(level.Character.Rect))
                {
                    level.CoinObjects[i].Sprite.Kill();
                    level.CoinObjects.RemoveAt(i);
                    level.Points++;
                    continue;
                }
                
                if (!AtScreen(level.CoinObjects[i]))
                    continue;

                level.CoinObjects[i].Sprite.X = level.CoinObjects[i].X - Position.X;
                level.CoinObjects[i].Sprite.Y = level.CoinObjects[i].Y - Position.Y;
                displayedObjects.Insert(0, level.CoinObjects[i].Sprite);
            }

            foreach (var wallObject in level.WallObjects.Where(AtScreen))
            {
                wallObject.Sprite.X = wallObject.X - Position.X;
                wallObject.Sprite.Y = wallObject.Y - Position.Y;
                displayedObjects.Add(wallObject.Sprite);
            }

            level.Character.Sprite.X = level.Character.X - Position.X;
            level.Character.Sprite.Y = level.Character.Y - Position.Y;
            displayedObjects.Add(level.Character.Sprite);

            displayedObjects.Draw(Video.Screen);

            var textSurface = font.Render(string.Format("Pellets: {0}", level.Points), Color.Red, true);            
            Video.Screen.Blit(textSurface, new Point((640 - textSurface.Width) / 2, 0));

            textSurface = font.Render(string.Format("Fps: {0}; Visible objects: {1}", Events.Fps, displayedObjects.Count), Color.Red, true);
            Video.Screen.Blit(textSurface, new Point((640 - textSurface.Width) / 2, textSurface.Height));

            Video.Screen.Update();
        }

        public void Follow(GameObject @object)
        {
            Position = new Point(@object.X - Video.Screen.Width / 2, @object.Y - Video.Screen.Height / 2);
            Rect = new Rectangle(Position, Video.Screen.Size);
        }

        private bool AtScreen(GameObject @object)
        {
            return Rect.IntersectsWith(@object.Rect);
        }
    }
}