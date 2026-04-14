using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chicken_House_4
{
    internal class Egg:MenuItem, IDisposable
    {

        public int Quality { get; private set; }

      

        public override void Obtain() { }

        public void Crack() { }

        public override void Cook() { }

        public override void Serve() { }

        public void Dispose()
        {

        }
    }
}
