namespace FileConsumerApi.Dto
{
    public class ConsumerFileDto
    {
        public int Id { get; set; }
        public required string Filename { get; set; }
        public DateTime Created { get; set; }
    }
}
