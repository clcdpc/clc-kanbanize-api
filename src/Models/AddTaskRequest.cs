using System;
using System.Collections.Generic;
using System.Linq;

namespace Clc.Kanbanize
{
    public class AddTaskRequest
    {
        public int boardid { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string priority { get; set; } = null;
        public string assignee { get; set; } = null;
        public string color { get; set; } = null;
        public string tags { get; set; } = null;
        public string @type { get; set; } = null;
        public DateTime? Deadline { get; set; } = null;
        public string extlink { get; set; }
        public string lane { get; set; }
        public string column { get; set; }

        public AddTaskRequest() { }

        public AddTaskRequest(int _boardid, string _title, string _description)
        {
            boardid = _boardid;
            title = _title;
            description = _description;
        }

        public List<string> TagList => string.IsNullOrWhiteSpace(tags) ? new List<string>() : tags.Split(' ').ToList();
    }
}
