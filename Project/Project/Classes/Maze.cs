using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    public class Maze
    {
        public Entity[,] Entity_Data;
        public int Rows;
        public int Columns;

        public Maze(int rows, int columns)
        {
            Rows = rows; Columns = columns;
            Entity_Data = new Entity[Rows, Columns];
        }
        public void GameOver()
        {

        }
        public void GameWinner()
        {

        }
        public void RemoveEntity(int row, int column)
        {
            Entity_Data[row, column] = null;
        }
    }
}
