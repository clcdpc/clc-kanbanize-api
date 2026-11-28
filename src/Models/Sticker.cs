using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Clc.Kanbanize
{
    public class Sticker
    {
        public int sticker_id { get; set; }
        public int icon_type { get; set; }
        public int icon_id { get; set; }
        public string label { get; set; }
        public string color { get; set; }
        public int availability { get; set; }
        public int is_enabled { get; set; }
        public override string ToString() => $"{sticker_id} - {label}";
    }

}
