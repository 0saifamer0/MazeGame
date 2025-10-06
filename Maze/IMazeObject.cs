using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maze
{
    public interface IMazeObject
    {
        public char Icon { get; } // The shape of the maze object
        public bool IsSolid { get; } // Movement block
    }
}
