using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    internal class Super_State: IState
    {
        private Super_State() { }
        private static Super_State instance = new Super_State();
        public static Super_State Instance { get { return instance; } }

        public void Eat_Apple(Player player)
        {
            player.Heal();
        }
        public void Take_Diamond(Player player)
        {
            player.GetDiamond(2);
        }
        public void Hit_Ghost(Player player)
        {
            player.SwitchState(Normal_State.Instance);
        }
    }
}
