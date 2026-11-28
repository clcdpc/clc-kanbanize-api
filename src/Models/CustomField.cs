using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clc.Kanbanize
{
    public class CustomField
    {
        public string name { get; set; }
        public string color { get; set; }
        public int is_immutable { get; set; }
        public int is_always_present { get; set; }
        public int all_properties_are_locked { get; set; }
        public int availability { get; set; }
        public int is_enabled { get; set; }
        public string prefix { get; set; }
        public string suffix { get; set; }
        public int display_width { get; set; }
        public int uniqueness_of_values { get; set; }
        public int value_is_required { get; set; }
        public object default_value { get; set; }
        public string type { get; set; }
        public int field_id { get; set; }
        public int decimal_places { get; set; }
        public object min_value { get; set; }
        public int? max_value { get; set; }
    }

}
