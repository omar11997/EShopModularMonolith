namespace Shared.Messaging.Events
{
    public record IntegrationEvent
    {
        public Guid EventId { get; set; } = Guid.NewGuid();

        public DateTime OccuredOn { get; set;} = DateTime.Now;

        public string EventType => GetType().AssemblyQualifiedName;
    }
}
