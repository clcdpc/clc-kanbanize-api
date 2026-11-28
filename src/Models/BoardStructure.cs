using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clc.Kanbanize.Models
{
    public class Column
    {
        public int workflow_id { get; set; }
        public int section { get; set; }
        public int parent_column_id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string color { get; set; }
        public int limit { get; set; }
        public int cards_per_row { get; set; }
        public int flow_type { get; set; }
        public object card_ordering { get; set; }
        public object[] checklist_items { get; set; }

        public override string ToString() => $"{name}";
    }


    public class Lane
    {
        public int workflow_id { get; set; }
        public int parent_lane_id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string color { get; set; }

        public override string ToString() => $"{name}";
    }


    public class Workflow
    {
        public int type { get; set; }
        public int position { get; set; }
        public int is_enabled { get; set; }
        public int is_collapsible { get; set; }
        public string name { get; set; }
        public int[] top_lanes { get; set; }
        public int[] bottom_lanes { get; set; }
        public int[] top_columns { get; set; }
        public int[] bottom_columns { get; set; }
        public object section_columns { get; set; }
        public override string ToString() => $"{name}";
    }


    public class MergedArea
    {
        public int primary_column_id { get; set; }
        public int limit { get; set; }
        public string card_ordering { get; set; }
        public int[] lane_ids { get; set; }
        public int[] column_ids { get; set; }
    }

    public class BoardStructure
    {
        public string version { get; set; }
        public int workspace_id { get; set; }
        public int board_id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int is_archived { get; set; }
        public int[] workflow_order { get; set; }
        public Dictionary<string, Workflow> workflows { get; set; }
        public Dictionary<string, Lane> lanes { get; set; }
        public Dictionary<string, Column> columns { get; set; }
        public object child_lanes { get; set; }
        public object child_columns { get; set; }
        public object column_checklist_items { get; set; }
        public int size_type { get; set; }
        public int allow_exceeding { get; set; }
        public int autoarchive_cards_after { get; set; }
        public int limit_type { get; set; }
        public int allow_repeating_custom_card_ids { get; set; }
        public int is_discard_reason_required { get; set; }
        public object cell_card_orderings { get; set; }
        public object cell_limits { get; set; }
        public object lane_section_limits { get; set; }
        public Dictionary<string, MergedArea> merged_areas { get; set; }
        public int revision { get; set; }
    }
}
