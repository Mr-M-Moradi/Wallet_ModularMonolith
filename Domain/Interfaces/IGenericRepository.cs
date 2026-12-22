using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IGenericRepository<T>
     where T : class, IEntityId     // :این به این معنیه که T میتونه از هر کلاسی باشه
    {
       //without generic T بعلاوه این بخش هم بخاطر جنریک اضافه شد  <T> where T : class  هدف اینکه این اینترفیس یکبارساخته بشه
        //public Wallet Create(Wallet newWallet);

        Task<T?> GetByIdAsync(Guid Id);
        Task<bool> AddAsync(T YourEntity);
        Task<T> UpdateAsync(T YourEntity);
        Task RemoveAsync(T YourEntity);

    }
}

// Wallet.Domain/ValueObjects/Money.cs!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
//namespace Wallet.Domain.ValueObjects;

//public record Money
//{
//    public decimal Value { get; }
//    public Currency Currency { get; }

//    public Money(decimal value, Currency currency)
//    {
//        Value = value;
//        Currency = currency;
//    }

//    public Money Add(Money other)
//    {
//        if (Currency != other.Currency)
//            throw new DomainException("واحد پول متفاوت است");

//        return new Money(Value + other.Value, Currency);
//    }

//    public bool IsLessThan(Money other) => Value < other.Value;
//}
