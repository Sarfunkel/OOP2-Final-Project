using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    internal class Player : Entity
    {
        private int energy, energy_max, diamonds, lives;
        private bool use_diamonds;
        private Direction current_Direction;
        private IState state;

        public Player(int row, int column)
        {
            energy = 100;
            energy_max = 100;
            diamonds = 0;
            lives = 3;
            use_diamonds = false;
            current_Direction = Direction.NONE;
            state = new Normal_State();
        }
        Maze maze = new Maze();
        void Heal()
        {
            energy = energy_max;
        }
        void Lose_Life()
        {
            lives--;
            if (lives <= 0)
            {
                maze.GameOver();
            }
            else
            {
                Heal();
            }
        }
        void Lose_Energy(int damage)
        {
            energy -= damage;
            if (energy <= 0) { Lose_Life(); }
        }
        void Open_Door(Entity entity)
        {
            if (entity is Item item)
            {
                if (item.type == ItemType.Door)
                {
                    if ((diamonds > 0) && (use_diamonds == true))
                    {
                        diamonds--;
                        maze.RemoveEntity(entity.row, entity.column);
                    }
                }
            }
        }
    }
}
