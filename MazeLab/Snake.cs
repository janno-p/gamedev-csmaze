using SFML.Window;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MazeLab
{
    public class Snake : Item
    {
        private delegate bool MoveDelegate(bool undo);
        
        private MoveDelegate currentMove;
        private readonly IList<Tuple<MoveDelegate, bool>> moveHistory = new List<Tuple<MoveDelegate, bool>>();
        
        public int CoinCount { get; set; }
        
        public IList<Item> Walls { get; set; }
        
        public void OnKeyPressed(object sender, KeyEventArgs args)
        {
            var moveDelegate = SelectMove(args.Code);
            if (moveDelegate == null)
                return;
            
            moveHistory.Insert(0, new Tuple<MoveDelegate, bool>(moveDelegate, true));
        }
        
        public void OnKeyReleased(object sender, KeyEventArgs args)
        {
            var moveDelegate = SelectMove(args.Code);
            if (moveDelegate == null || moveHistory.Count < 1)
                return;
            
            if (moveHistory[0].Item1 == moveDelegate)
            {
                moveHistory.RemoveAt(0);
                moveHistory.Insert(0, new Tuple<MoveDelegate, bool>(moveDelegate, false));
            }
            else
                RemoveAll(moveDelegate);
        }
        
        public void Update()
        {
            if (currentMove != null && !currentMove.Invoke(false))
            {
                if (Walls.Any(w => w.IntersectsWith(this)))
                    currentMove.Invoke(true);
                else
                    return;
            }
            
            currentMove = null;
            
            while (moveHistory.Count > 0 && !moveHistory[0].Item2)
                RemoveAll(moveHistory[0].Item1);
            
            if (moveHistory.Count == 0)
                return;
            
            currentMove = moveHistory[0].Item1;
        }
        
        public string GetDirections()
        {
            var result = new StringBuilder();
            foreach (var direction in moveHistory)
                result.AppendFormat("{0}{1}", result.Length > 0 ? "," : string.Empty, direction);
            return result.ToString();
        }
        
        private void RemoveAll(MoveDelegate moveDelegate)
        {
            for (var i = moveHistory.Count - 1; i >= 0; i--)
                if (moveHistory[i].Item1 == moveDelegate)
                    moveHistory.RemoveAt(i);
        }
        
        private MoveDelegate SelectMove(Keyboard.Key key)
        {
            switch (key)
            {
                case Keyboard.Key.Left:
                    return MoveLeft;
                case Keyboard.Key.Right:
                    return MoveRight;
                case Keyboard.Key.Up:
                    return MoveUp;
                case Keyboard.Key.Down:
                    return MoveDown;
            }
            
            return null;
        }
        
        private bool MoveLeft(bool undo)
        {
            X += undo ? 4 : -4;
            return X % 32 == 0;
        }
        
        private bool MoveRight(bool undo)
        {
            X += undo ? -4 : 4;
            return X % 32 == 0;
        }
        
        private bool MoveUp(bool undo)
        {
            Y += undo ? 4 : -4;
            return Y % 32 == 0;
        }
        
        private bool MoveDown(bool undo)
        {
            Y += undo ? -4 : 4;
            return Y % 32 == 0;
        }
    }
}