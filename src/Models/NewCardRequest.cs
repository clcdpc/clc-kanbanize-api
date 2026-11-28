using System;
using System.Collections.Generic;
using System.Text;

namespace Clc.Kanbanize.Models
{
    public class NewCardRequest
    {
        public int? template_id { get; set; }
        public Card_Properties_To_Copy[] card_properties_to_copy { get; set; }
        public Custom_Fields_To_Copy[] custom_fields_to_copy { get; set; }
        public int? column_id { get; set; }
        public int? lane_id { get; set; }
        public int? position { get; set; }
        public int? track { get; set; }
        public string planned_start_date { get; set; }
        public string planned_end_date { get; set; }
        public DateTime? actual_start_time { get; set; }
        public DateTime? actual_end_time { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string custom_id { get; set; }
        public int? owner_user_id { get; set; }
        public int? type_id { get; set; }
        public int? size { get; set; }
        public int? priority { get; set; }
        public string color { get; set; }
        public DateTime? deadline { get; set; }
        public string reference { get; set; }
        public Block_Reason2 block_reason { get; set; }
        public Stickers_To_Add[] stickers_to_add { get; set; }
        public int[] tag_ids_to_add { get; set; }
        public int[] tag_ids_to_remove { get; set; }
        public int[] co_owner_ids_to_add { get; set; }
        public int[] co_owner_ids_to_remove { get; set; }
        public int[] watcher_ids_to_add { get; set; }
        public int[] watcher_ids_to_remove { get; set; }
        public Custom_Fields_To_Add_Or_Update[] custom_fields_to_add_or_update { get; set; }
        public int[] custom_field_ids_to_remove { get; set; }
        public Attachments_To_Add[] attachments_to_add { get; set; }
        public Subtasks_To_Add[] subtasks_to_add { get; set; }
        public Column_Checklist_Items_To_Check_Or_Update[] column_checklist_items_to_check_or_update { get; set; }
        public Annotations_To_Add[] annotations_to_add { get; set; }
        public Links_To_Existing_Cards_To_Add_Or_Update[] links_to_existing_cards_to_add_or_update { get; set; }
        public Links_To_New_Cards_To_Add[] links_to_new_cards_to_add { get; set; }
        public int? watch { get; set; }
        public DateTime? created_at { get; set; }
        public int? is_archived { get; set; }
        public int? version_id { get; set; }
        public DateTime? archived_at { get; set; }
        public int? is_discarded { get; set; }
        public int? discard_reason_id { get; set; }
        public string discard_comment { get; set; }
        public DateTime? discarded_at { get; set; }
        public string exceeding_reason { get; set; }

        public NewCardRequest()
        {

        }

        public NewCardRequest(int columnId, int laneId, string title, string description = "")
        {
            column_id = columnId;
            lane_id = laneId;
            this.title = title;
            this.description = description;
        }
    }

    public class Block_Reason2
    {
        public int reason_id { get; set; }
        public string comment { get; set; }
        public int[] users { get; set; }
        public string date { get; set; }
        public int[] cards { get; set; }
    }

    public class Card_Properties_To_Copy
    {
        public string[] properties { get; set; }
        public int card_id { get; set; }
    }

    public class Custom_Fields_To_Copy
    {
        public int[] field_ids { get; set; }
        public int card_id { get; set; }
    }

    public class Stickers_To_Add
    {
        public int sticker_id { get; set; }
        public int if_not_present { get; set; }
    }

    public class Custom_Fields_To_Add_Or_Update
    {
        public int field_id { get; set; }
        public string value { get; set; }
        public Selected_Values_To_Add_Or_Update[] selected_values_to_add_or_update { get; set; }
        public int[] selected_value_ids_to_remove { get; set; }
        public string other_value { get; set; }
        public int[] contributor_ids_to_add { get; set; }
        public int[] contributor_ids_to_remove { get; set; }
        public Files_To_Add[] files_to_add { get; set; }
        public Files_To_Update[] files_to_update { get; set; }
        public int[] file_ids_to_remove { get; set; }
        public int vote { get; set; }
        public string comment { get; set; }
        public Selected_Cards_To_Add_Or_Update[] selected_cards_to_add_or_update { get; set; }
        public int[] selected_card_ids_to_remove { get; set; }
    }

    public class Selected_Values_To_Add_Or_Update
    {
        public int value_id { get; set; }
        public int position { get; set; }
    }

    public class Files_To_Add
    {
        public string file_name { get; set; }
        public string link { get; set; }
        public int position { get; set; }
    }

    public class Files_To_Update
    {
        public int id { get; set; }
        public string file_name { get; set; }
        public string link { get; set; }
        public int position { get; set; }
    }

    public class Selected_Cards_To_Add_Or_Update
    {
        public int selected_card_id { get; set; }
        public int position { get; set; }
    }

    public class Attachments_To_Add
    {
        public string file_name { get; set; }
        public string link { get; set; }
        public int position { get; set; }
    }

    public class Subtasks_To_Add
    {
        public string description { get; set; }
        public int owner_user_id { get; set; }
        public int is_finished { get; set; }
        public int position { get; set; }
        public Attachments_To_Add[] attachments_to_add { get; set; }
    }

    public class Column_Checklist_Items_To_Check_Or_Update
    {
        public int item_id { get; set; }
        public string comment { get; set; }
    }

    public class Annotations_To_Add
    {
        public string comment_id { get; set; }
        public string thread_id { get; set; }
        public string content { get; set; }
    }

    public class Links_To_Existing_Cards_To_Add_Or_Update
    {
        public int linked_card_id { get; set; }
        public string link_type { get; set; }
        public int linked_card_position { get; set; }
        public int card_position { get; set; }
    }

    public class Links_To_New_Cards_To_Add
    {
        public string linked_new_card_reference { get; set; }
        public string link_type { get; set; }
        public int linked_card_position { get; set; }
        public int card_position { get; set; }
    }

}
