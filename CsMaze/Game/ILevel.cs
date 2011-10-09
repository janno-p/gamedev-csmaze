using SdlDotNet.Graphics.Sprites;

namespace CsMaze
{
	public interface ILevel
	{
	    Sprite Character { get; }
        int Points { get; set; }
	}
}