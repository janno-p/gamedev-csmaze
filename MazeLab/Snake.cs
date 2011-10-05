
namespace MazeLab
{
    public class Snake : Item
    {
        public int CoinCount { get; set; }
        
        public string GetDirections()
        {
            return string.Empty;
        }
        
        /*
         * private delegate bool MoveDelegate(bool undo = false);

        private MoveDelegate currentMove;
        private readonly IList<Tuple<MoveDelegate, bool>> moveDelegates = new List<Tuple<MoveDelegate, bool>>();

        public int Pellets { get; set; }
        public SpriteCollection WallSprites { private get; set; }
        
        public Snake()
        {
            Pellets = 0;
        }

        public override void Update(TickEventArgs args)
        {
            base.Update(args);

            if (currentMove != null && !currentMove.Invoke())
            {
                if (WallSprites.IntersectsWith(this).Any())
                    currentMove.Invoke(true);
                else return;
            }

            currentMove = null;

            while (moveDelegates.Count > 0 && !moveDelegates[0].Item2)
                RemoveAll(moveDelegates[0].Item1);

            if (moveDelegates.Count == 0)
                return;

            currentMove = moveDelegates[0].Item1;
        }

        public override void Update(KeyboardEventArgs args)
        {
            base.Update(args);

            MoveDelegate moveDelegate = null;
            switch (args.Key)
            {
                case Key.LeftArrow:
                    moveDelegate = MoveLeft;
                    break;
                case Key.RightArrow:
                    moveDelegate = MoveRight;
                    break;
                case Key.UpArrow:
                    moveDelegate = MoveUp;
                    break;
                case Key.DownArrow:
                    moveDelegate = MoveDown;
                    break;
            }

            if (moveDelegate == null)
                return;
            
            if (args.Down)
                moveDelegates.Insert(0, new Tuple<MoveDelegate, bool>(moveDelegate, true));
            else if (moveDelegates.Count > 0)
            {
                if (moveDelegates[0].Item1 == moveDelegate)
                {
                    moveDelegates.RemoveAt(0);
                    moveDelegates.Insert(0, new Tuple<MoveDelegate, bool>(moveDelegate, false));
                }
                else RemoveAll(moveDelegate);
            }
        }

        public string GetDirections()
        {
            var sb = new StringBuilder();
            foreach (var direction in moveDelegates)
                sb.AppendFormat("{0}{1}", sb.Length == 0 ? "" : ",", direction);
            return sb.ToString();
        }

        private void RemoveAll(MoveDelegate moveDelegate)
        {
            for (var i = moveDelegates.Count - 1; i >= 0; i--)
                if (moveDelegates[i].Item1 == moveDelegate)
                    moveDelegates.RemoveAt(i);
        }
        
        private bool MoveLeft(bool undo = false)
        {
            X += undo ? 4 : -4;
            return X % 32 == 0;
        }

        private bool MoveRight(bool undo = false)
        {
            X += undo ? -4 : 4;
            return X % 32 == 0;
        }

        private bool MoveUp(bool undo = false)
        {
            Y += undo ? 4 : -4;
            return Y % 32 == 0;
        }

        private bool MoveDown(bool undo = false)
        {
            Y += undo ? -4 : 4;
            return Y % 32 == 0;
        }*/
    }
}