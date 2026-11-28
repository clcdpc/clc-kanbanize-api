using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Clc.Kanbanize
{
    public class KanbanizeUser
    {
        public int user_id { get; set; }
        public string username { get; set; }
        public string realname { get; set; }
        public string avatar { get; set; }


        public override string ToString() => $"{realname} ({username})";
    }
}
