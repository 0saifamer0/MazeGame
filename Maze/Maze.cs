using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maze
{
    public class Maze
    {
        private int _width;
        private int _height;
        private Player _player;
        private IMazeObject[,] _mazeObjectsArray;

        public Maze(int width , int height)
        {
            _width = width;
            _height = height;
            _mazeObjectsArray = new IMazeObject[width, height];
            _player = new Player()
            {
                X = 1,
                Y = 1,
            };
        }

        public void DrawMaze()
        {
            Console.Clear();

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    if (x == 39 && y == 19)
                    {
                        _mazeObjectsArray[x, y] = new EmptySpace();

                        Console.Write(_mazeObjectsArray[x, y].Icon);
                    }
                    else if (x == 0 || y == 0 || x == _width - 1  || y == _height - 1) 
                    {
                        _mazeObjectsArray[x, y] = new Wall();

                        Console.Write(_mazeObjectsArray[x, y].Icon);
                    }
                    else if (x == _player.X && y == _player.Y)
                    {
                        Console.Write(_player.Icon);
                    }
                    else if (x % 3 == 0 && y % 3 == 0)
                    {
                        _mazeObjectsArray[x, y] = new Wall();

                        Console.Write(_mazeObjectsArray[x, y].Icon);
                    }
                    else if (x % 5 == 0 && y % 5 == 0)
                    {
                        _mazeObjectsArray[x, y] = new Wall();

                        Console.Write(_mazeObjectsArray[x, y].Icon);
                    }
                    else
                    {
                        _mazeObjectsArray[x, y] = new EmptySpace();

                        Console.Write(_mazeObjectsArray[x, y].Icon);
                    }
                }

                Console.WriteLine();
            }
        }

        public void MovePlayer()
        {
            ConsoleKeyInfo userInput = Console.ReadKey();

            ConsoleKey key = userInput.Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    UpdatePlayer(0, -1);
                    break;
                case ConsoleKey.DownArrow:
                    UpdatePlayer(0, 1);
                    break;
                case ConsoleKey.LeftArrow:
                    UpdatePlayer(-1, 0);
                    break;
                case ConsoleKey.RightArrow:
                    UpdatePlayer(1, 0);
                    break;
            }
        }

        private void UpdatePlayer(int dx , int dy)
        {
            int newX = _player.X + dx;
            int newY = _player.Y + dy;

            if (newX < _width && newX >= 0 && newY < _height && newY >= 0 && _mazeObjectsArray[newX,newY].IsSolid == false)
            {
                _player.X = newX;
                _player.Y = newY;
                DrawMaze();
            }
        }
    }
}
