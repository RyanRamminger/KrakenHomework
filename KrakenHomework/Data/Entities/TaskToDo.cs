namespace KrakenHomework.Data.Entities
{
    public class TaskToDo
    {
        public int Id { get; set; }
        public int? TaskNumber { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public bool IsCompleted { get; set; }

        public TaskToDo()
                {
                    Id = 0;
                    TaskNumber = null;
                    TaskName = string.Empty;
                    TaskDescription = string.Empty;
                    IsCompleted = false;
                }
    }
}
