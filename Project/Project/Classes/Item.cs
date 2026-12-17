using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    internal class Item : Entity
    {
        string ImageFile;
        public ItemType type { get; set; }
    }
}
