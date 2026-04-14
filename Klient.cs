using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chicken_House_4
{
    internal class Klient
    {
        public string Name { get; }

        public List<MenuItem> Items { get; }

        public Klient(string name)
        {
            Name = name;
            Items = new List<MenuItem>();
        }
    }
}
