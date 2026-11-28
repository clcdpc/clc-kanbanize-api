using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clc.Kanbanize
{
    public class Workspace
    {
        public int workspace_id { get; set; }
        public int type { get; set; }
        public int is_archived { get; set; }
        public string name { get; set; }
    }

}
