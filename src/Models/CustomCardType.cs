using System;
using System.Collections.Generic;
using System.Text;

namespace Clc.Kanbanize.Models
{
    public class CustomCardType
    {
        public int type_id { get; set; }
        public int icon_type { get; set; }
        public int icon_id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string color { get; set; }
        public int card_color_sync { get; set; }
        public int all_properties_are_locked { get; set; }
        public int availability { get; set; }
        public int is_enabled { get; set; }

        public override string ToString()
        {
            return $"{type_id} - {name}";
        }
    }
}
