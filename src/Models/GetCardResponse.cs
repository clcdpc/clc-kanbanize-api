using System;
using System.Collections.Generic;
using System.Text;

namespace Clc.Kanbanize.Models
{
    public class GetCardResponse
    {
        public int card_id { get; set; }
        public string custom_id { get; set; }
        public int board_id { get; set; }
        public int? workflow_id { get; set; }
        public string title { get; set; }
        public int? owner_user_id { get; set; }
        public int? type_id { get; set; }
        public string color { get; set; }
        public int? section { get; set; }
        public int column_id { get; set; }
        public int lane_id { get; set; }
        public int? position { get; set; }
        public string description { get; set; }
        public int? size { get; set; }
        public int? priority { get; set; }
        public DateTime? deadline { get; set; }
        public Reporter reporter { get; set; }
        public DateTime? created_at { get; set; }
        public int? revision { get; set; }
        public DateTime? last_modified { get; set; }
        public DateTime? in_current_position_since { get; set; }
        public int? is_blocked { get; set; }
        public Child_Card_Stats child_card_stats { get; set; }
        public int? finished_subtask_count { get; set; }
        public int? unfinished_subtask_count { get; set; }
        public Attachment[] attachments { get; set; }
        public Custom_Fields[] custom_fields { get; set; }
        public GetCardResponseSticker[] stickers { get; set; }
        public int[] tag_ids { get; set; }
        public int[] co_owner_ids { get; set; }
        public int[] watchers_ids { get; set; }
        public Block_Reason block_reason { get; set; }
        //public Annotation[] annotations { get; set; }
        public Subtask[] subtasks { get; set; }
        public Linked_Cards[] linked_cards { get; set; }
    }

    public class Attachment
    {
        public int id { get; set; }
        public string file_name { get; set; }
        public string link { get; set; }
    }

    public class GetCardResponseSticker
    {
        public int id { get; set; }
        public int sticker_id { get; set; }
    }

    public class Subtask
    {
        public int subtask_id { get; set; }
        public string description { get; set; }
        public object owner_user_id { get; set; }
        public object finished_at { get; set; }
        public int position { get; set; }
        public object[] attachments { get; set; }

        public override string ToString() => description;
    }

    public class Linked_Cards
    {
        public int card_id { get; set; }
        public string link_type { get; set; }
    }

    public class Block_Reason
    {
        public int block_type { get; set; }
        public int reason_id { get; set; }
        public string comment { get; set; }

        public Block_Reason()
        {

        }

        public Block_Reason(int reasonId)
        {
            reason_id = reasonId;
        }
    }
}
