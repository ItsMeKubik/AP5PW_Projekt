﻿using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Domain.Entities
{
    public class Entity<TKey> : IEntity<TKey>
    {
        public required TKey Id { get; set; }
    }
}