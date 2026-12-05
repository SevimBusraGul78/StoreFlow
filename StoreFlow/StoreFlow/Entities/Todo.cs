namespace StoreFlow.Entities
{
    public class Todo
    {
        public int TodoID { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

        public string? Priority {  get; set; } 


    }
}
