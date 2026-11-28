namespace Clc.Kanbanize
{
    public class BlockCardRequest
    {
        public string comment { get; set; }
        public int reason_id { get; set; }
        public string date { get; set; }
        public int[] cards { get; set; }

        public BlockCardRequest(string _comment, int _reason_id, string _date, int cardId)
        {
            comment = _comment;
            reason_id = _reason_id;
            date = _date;
            cards = new[] { cardId };
        }
    }
}
