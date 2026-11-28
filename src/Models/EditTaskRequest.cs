namespace Clc.Kanbanize
{
    public class EditTaskRequest
    {
        public int boardid { get; set; }
        public int taskid { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string color { get; set; }
        public string tags { get; set; }
    }
}
