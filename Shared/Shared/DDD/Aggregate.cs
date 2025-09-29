namespace Shared.DDD
{
    /// <summary>
    /// An Aggregate is a cluster/group of domain objects (like Entities or Value Objects)
    /// that are treated as a single unit when performing operations (like saving, updating, deleting).
    /// Aggregate Root :The Aggregate Root is the main entity of the aggregate — it's the only entry point for modifying or accessing anything inside the aggregate.
    /// </summary>
    /// <typeparam name="TId"></typeparam>
    public abstract class Aggregate<TId> : Entity<TId>, IAggregate<TId>
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public IDomainEvent[] ClearDomainsEvents()
        {
            IDomainEvent[] dequuedEvents = _domainEvents.ToArray();
            _domainEvents.Clear();
            return dequuedEvents;
        }
        public void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }
       
    }
   
}
