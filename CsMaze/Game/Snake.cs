using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SdlDotNet.Core;
using SdlDotNet.Graphics;
using SdlDotNet.Input;

namespace CsMaze.Game
{
	public class Snake : GameObject
	{
        private delegate Point MoveDelegate();

	    private MoveDelegate currentMove;
        private readonly IList<Tuple<MoveDelegate, bool>> moveDelegates = new List<Tuple<MoveDelegate, bool>>();

        public IList<GameObject> WallObjects { private get; set; }

        public Snake(Surface surface) : base(surface)
        {
            Events.Tick += OnTick;
            Events.KeyboardDown += OnKeyboardDown;
            Events.KeyboardUp += OnKeyboardUp;
        }

        private void OnTick(object sender, TickEventArgs args)
        {
            var currentPosition = new Point(X, Y);
            var nextPosition = currentMove != null ? currentMove() : currentPosition;

            if (currentPosition != nextPosition && !WallObjects.Any(x => x.Rect.IntersectsWith(nextPosition)))
            {
                X = nextPosition.X;
                Y = nextPosition.Y;
                if (!IsGridAligned())
                    return;
            }

            currentMove = null;

            while (moveDelegates.Count > 0 && !moveDelegates[0].Item2)
                RemoveAll(moveDelegates[0].Item1);

            if (moveDelegates.Count == 0)
                return;

            currentMove = moveDelegates[0].Item1;
        }

        private void OnKeyboardDown(object sender, KeyboardEventArgs args)
        {
            var moveDelegate = SelectMoveDelegate(args.Key);
            if (moveDelegate != null)
                moveDelegates.Insert(0, new Tuple<MoveDelegate, bool>(moveDelegate, true));
        }

        private void OnKeyboardUp(object sender, KeyboardEventArgs args)
        {
            var moveDelegate = SelectMoveDelegate(args.Key);
            if (moveDelegate == null || moveDelegates.Count < 1)
                return;

            if (moveDelegates[0].Item1 == moveDelegate)
            {
                moveDelegates.RemoveAt(0);
                moveDelegates.Insert(0, new Tuple<MoveDelegate, bool>(moveDelegate, false));
            }
            else RemoveAll(moveDelegate);
        }

        private MoveDelegate SelectMoveDelegate(Key key)
        {
            switch (key)
            {
                case Key.LeftArrow:
                    return MoveLeft;
                case Key.RightArrow:
                    return MoveRight;
                case Key.UpArrow:
                    return MoveUp;
                case Key.DownArrow:
                    return MoveDown;
                default:
                    return null;
            }
        }

        private void RemoveAll(MoveDelegate moveDelegate)
        {
            for (var i = moveDelegates.Count - 1; i >= 0; i--)
                if (moveDelegates[i].Item1 == moveDelegate)
                    moveDelegates.RemoveAt(i);
        }
        
        private Point MoveLeft()
        {
            return new Point(X - 4, Y);
        }

        private Point MoveRight()
        {
            return new Point(X + 4, Y);
        }

        private Point MoveUp()
        {
            return new Point(X, Y - 4);
        }

        private Point MoveDown()
        {
            return new Point(X, Y + 4);
        }

        private bool IsGridAligned()
        {
            return (X % 32) == 0 && (Y % 32) == 0;
        }
	}

    public static class RectangleExtensions
    {
        public static bool IntersectsWith(this Rectangle rectangle, Point p)
        {
            return rectangle.IntersectsWith(new Rectangle(p, new Size(32, 32)));
        }
    }
}
