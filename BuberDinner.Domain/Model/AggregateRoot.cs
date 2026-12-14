using System;
using System.Collections.Generic;
using System.Text;

namespace BuberDinner.Domain.Model
{
    public abstract class AggregateRoot<TId> : Entity<TId> where TId : notnull
    {
        protected AggregateRoot(TId id) : base(id)
        {
        }

    }
}
