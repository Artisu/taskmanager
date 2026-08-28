public class TodoTask
{
    public string Content { get; set; }
    public bool Completed { get; set; }

    public TodoTask(string content)
	{
        this.Content = content;
	}
}
