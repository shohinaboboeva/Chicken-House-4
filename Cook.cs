using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chicken_House_4
{
    internal class Cook
    {
        public event EventHandler Process;

        public void Subscribe(Server server)
        {
            server.AAAAA += ProcessOrders;
        }

        private void ProcessOrders(object sender, ClassDostavka e)
        {
            foreach (var chicken in e.Table.Get<Chicken>())
            {
                chicken.Obtain();
                chicken.CutUp();
                chicken.Cook();
            }

            foreach (var egg in e.Table.Get<Egg>())
            {
                egg.Obtain();
                using (egg)
                {
                    egg.Crack();
                   
                }
                egg.Cook();
            }

            foreach (var drink in e.Table.Get<Drink>())
            {
                drink.Obtain();
            }

            Process?.Invoke(this, EventArgs.Empty);
        }
    }
}
