using System;

namespace Domain.Entities
{
    //for all Id s
    public interface IEntityId
    {
        Guid Id{ get; }
    }
}