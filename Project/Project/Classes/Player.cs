using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    public class Player : Entity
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
            state = Normal_State.Instance;
        }
        public void Heal()
        {
            energy = energy_max;
        }
        public void Lose_Life()
        {
            lives--;
            if (lives <= 0)
            {
                Over_Event();
            }
            else
            {
                Heal();
            }
        }
        public void Lose_Energy(int damage)
        {
            energy -= damage;
            if (energy <= 0) { Lose_Life(); }
        }
        public void Open_Door(Entity entity)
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
        public void Move(Entity entity)
        {
            if (entity is Item item)
            {
                if (item.type == ItemType.Award)
                {
                    Winner_Event();
                }
            }
        }
        public void Get_Velocity()
        {

        }
        public void Check_Maze_Bounds()
        {

        }
        public void Can_Pass_Through()
        {

        }
        public void SwitchState(IState newState)
        {
            state = newState;
        }
        public void GetDiamond(int amount)
        {
            diamonds += amount;
        }

        public event Game_Event Winner_Event;
        public event Game_Event Over_Event;
        public void Initialize_Events(Maze maze)
        {
            Winner_Event += maze.GameWinner;
            Over_Event += maze.GameOver;
        }
    }
}
