using System;
using System.Collections.Generic;
using System.Text;

namespace BuberDinner.Domain.Model
{


    public abstract class valueObject : IEquatable<valueObject>
    {

        public abstract IEnumerable<object> GetEqualityComponents();

        public override bool Equals(object? obj)
        {
            if (obj is null || obj.GetType() != GetType())
                return false;
            var valueObject = (valueObject)obj;
            return GetEqualityComponents()
                  .SequenceEqual(valueObject.GetEqualityComponents());
        }

        public static bool operator ==(valueObject a, valueObject b)
        {
            return Equals(a, b);
        }

        public static bool operator !=(valueObject a, valueObject b)
        {
            return !Equals(a, b);
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x?.GetHashCode() ?? 0)
                .Aggregate((x, y) => x ^ y);
        }

        public bool Equals(valueObject? other)
        {
            return Equals((object?)other);
        }
    }


    public class Price : valueObject
    {
        public string Amount { get; set; }
        public string Currency { get; set; }

        public Price(string amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }

        public override IEnumerable<object> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
    }
}
