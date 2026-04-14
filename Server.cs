using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chicken_House_4
{
    internal class Server
    {
        public event EventHandler<ClassDostavka> AAAAA;

        private TableRequests table = new TableRequests();



        public void TakeOrder(string name, int chicken, int egg, bool drink)
        {
            for (int i = 0; i < chicken; i++)
                table.Add<Chicken>(name);

            for (int i = 0; i < egg; i++)
                table.Add<Egg>(name);

            if (drink)
                table.Add<Drink>(name);
        }

        public void SendOrders()
        {
            AAAAA?.Invoke(this, new ClassDostavka(table));
        }

        public void ServeFood(object sender, EventArgs e)
        {
            foreach (var item in table)
            {
                item.Serve();
            }
        }
    }
    
}
