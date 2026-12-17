using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    public sealed class Normal_State : IState
    {
        private Normal_State() { }
        private static Normal_State instance = new Normal_State();
        public static Normal_State Instance { get { return instance; } }
        public void Eat_Apple(Player player)
        {
            player.Heal();
            player.SwitchState(Super_State.Instance);
        }
        public void Take_Diamond(Player player)
        {
            player.GetDiamond(1);
        }
        public void Hit_Ghost(Player player)
        {
            Random rnd = new Random();
            int randomDamage = rnd.Next(20, 31);
            player.Lose_Energy(randomDamage);
        }
    }
}
