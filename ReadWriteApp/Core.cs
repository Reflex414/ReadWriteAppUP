using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadWriteApp
{
    internal class Core
    {
        public static RWNSEntities context = new RWNSEntities();
        public static Users CurrentUser { get; set; }
    }
}
