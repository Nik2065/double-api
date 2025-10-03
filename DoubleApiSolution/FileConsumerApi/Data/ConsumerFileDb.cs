namespace FileConsumerApi
{
    public class ConsumerFileDb
    {
        public int Id { get; set; }
        public required string Filename { get; set; }
        public required string State { get; set; }
        public required string LastCommand {  get; set; }
        public DateTime Created { get; set; }
    }
}
