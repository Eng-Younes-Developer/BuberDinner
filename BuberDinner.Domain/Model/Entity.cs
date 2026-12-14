using System;
using System.Collections.Generic;
using System.Text;

namespace BuberDinner.Domain.Model
{
    public abstract class Entity <TId> : IEquatable<Entity<TId>> where TId : notnull
    {
        public TId Id { get; protected set; }
        protected Entity(TId id)
        {
            Id = id;
        }


        public override bool Equals(object? obj)
        {
            return obj is Entity<TId> entity && Id.Equals(entity.Id);
        }

        public bool Equals(Entity<TId>? other)
        {
            return Equals((object?)other);
        }

        public static bool operator ==(Entity<TId> a, Entity<TId> b)
        {
            return Equals(a, b);
        }

        public static bool operator !=(Entity<TId> a, Entity<TId> b)
        {
            return !Equals(a, b);
        }
    }

    
}
