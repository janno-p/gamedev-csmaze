namespace CsMaze.Game
{
	public interface ILevel
	{
	    Snake Character { get; }
        int Points { get; set; }
	}
}