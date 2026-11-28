using System;
using System.Collections.Generic;
using System.Text;

namespace Clc.Kanbanize.Models
{
    public class BoardCardType
    {
        public int type_id { get; set; }
        public int? icon_type { get; set; }
        public int? icon_id { get; set; }
        public string color { get; set; }
        public int? card_color_sync { get; set; }
    }

}
