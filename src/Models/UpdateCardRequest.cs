using System;
using System.Collections.Generic;
using System.Text;

namespace Clc.Kanbanize.Models
{
    public partial class UpdateCardRequest
    {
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
        public IEnumerable<Stickers_To_Add> stickers_to_add { get; set; }
        public int[] sticker_ids_to_remove { get; set; }
        public int[] tag_ids_to_add { get; set; }
        public int[] tag_ids_to_remove { get; set; }
        public int[] co_owner_ids_to_add { get; set; }
        public int[] co_owner_ids_to_remove { get; set; }
        public int[] watcher_ids_to_add { get; set; }
        public int[] watcher_ids_to_remove { get; set; }
        public Custom_Fields_To_Add_Or_Update[] custom_fields_to_add_or_update { get; set; }
        public int[] custom_field_ids_to_remove { get; set; }
        public Attachments_To_Add[] attachments_to_add { get; set; }
        public Attachments_To_Update[] attachments_to_update { get; set; }
        public int[] attachment_ids_to_remove { get; set; }
        public Subtasks_To_Add[] subtasks_to_add { get; set; }
        public Subtasks_To_Update[] subtasks_to_update { get; set; }
        public Subtasks_To_Convert_Into_Cards[] subtasks_to_convert_into_cards { get; set; }
        public int[] subtask_ids_to_remove { get; set; }
        public Column_Checklist_Items_To_Check_Or_Update[] column_checklist_items_to_check_or_update { get; set; }
        public int[] column_checklist_item_ids_to_uncheck { get; set; }
        public Annotations_To_Add[] annotations_to_add { get; set; }
        public Annotations_To_Update[] annotations_to_update { get; set; }
        public Annotations_To_Remove[] annotations_to_remove { get; set; }
        public Links_To_Existing_Cards_To_Add_Or_Update[] links_to_existing_cards_to_add_or_update { get; set; }
        public Links_To_Existing_Cards_To_Remove[] links_to_existing_cards_to_remove { get; set; }
        public Links_To_New_Cards_To_Add[] links_to_new_cards_to_add { get; set; }
        public int? watch { get; set; }
        public int? is_archived { get; set; }
        public int? version_id { get; set; }
        public int? is_discarded { get; set; }
        public int? discard_reason_id { get; set; }
        public string discard_comment { get; set; }
        public string exceeding_reason { get; set; }
    }

    public class Attachments_To_Update
    {
        public int? id { get; set; }
        public string file_name { get; set; }
        public string link { get; set; }
        public int? position { get; set; }
    }

    public class Subtasks_To_Update
    {
        public int? subtask_id { get; set; }
        public string description { get; set; }
        public int? owner_user_id { get; set; }
        public int? is_finished { get; set; }
        public int? position { get; set; }
        public Attachments_To_Add[] attachments_to_add { get; set; }
        public Attachments_To_Update[] attachments_to_update { get; set; }
        public int[] attachment_ids_to_remove { get; set; }
    }

    public class Subtasks_To_Convert_Into_Cards
    {
        public int? subtask_id { get; set; }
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
        public Block_Reason block_reason { get; set; }
        public Stickers_To_Add[] stickers_to_add { get; set; }
        public int[] tag_ids_to_add { get; set; }
        public int[] co_owner_ids_to_add { get; set; }
        public int[] watcher_ids_to_add { get; set; }
        public Custom_Fields_To_Add_Or_Update[] custom_fields_to_add_or_update { get; set; }
        public Attachments_To_Add[] attachments_to_add { get; set; }
        public Attachments_To_Update[] attachments_to_update { get; set; }
        public int[] attachment_ids_to_remove { get; set; }
        public Subtasks_To_Add[] subtasks_to_add { get; set; }
        public Column_Checklist_Items_To_Check_Or_Update[] column_checklist_items_to_check_or_update { get; set; }
        public Links_To_Existing_Cards_To_Add_Or_Update[] links_to_existing_cards_to_add_or_update { get; set; }
        public Links_To_New_Cards_To_Add[] links_to_new_cards_to_add { get; set; }
        public int? watch { get; set; }
    }

    public class Annotations_To_Update
    {
        public string comment_id { get; set; }
        public string thread_id { get; set; }
        public string content { get; set; }
    }

    public class Annotations_To_Remove
    {
        public string comment_id { get; set; }
        public string thread_id { get; set; }
    }

    public class Links_To_Existing_Cards_To_Remove
    {
        public int? linked_card_id { get; set; }
        public string link_type { get; set; }
    }
}
