namespace Clc.Kanbanize
{
    public class Board
    {
        public int board_id { get; set; }
        public int workspace_id { get; set; }
        public int is_archived { get; set; }
        public string name { get; set; }
    }
}
