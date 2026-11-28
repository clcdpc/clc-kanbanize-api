namespace Clc.Kanbanize
{
    public class MoveTaskReuest
    {
        public int boardid { get; set; }
        public int taskid { get; set; }
        public string column { get; set; }
        public int? position { get; set; }
    }
}
