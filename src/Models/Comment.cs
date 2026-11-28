using System;

namespace Clc.Kanbanize
{
    public class Comment
    {
        public int comment_id { get; set; }
        public string type { get; set; }
        public string text { get; set; }
        public Attachment[] attachments { get; set; }
        public DateTime created_at { get; set; }
        public DateTime last_modified { get; set; }
        public Author author { get; set; }
    }

    public class Author
    {
        public string type { get; set; }
        public int value { get; set; }
    }

    public class Attachment
    {
        public int id { get; set; }
        public string file_name { get; set; }
        public string link { get; set; }
    }

}
