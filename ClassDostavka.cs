using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chicken_House_4
{
    internal class ClassDostavka:EventArgs
    {

        public TableRequests Table { get; }

        public ClassDostavka(TableRequests table)
        {
            Table = table;
        }  
    }
}
