using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<Guid, User> _store = new();

        // Return a snapshot to avoid issues when enumerating a live concurrent dictionary
        public IEnumerable<User> GetAll() => _store.Values.ToArray();

        public User? GetById(Guid id) => _store.TryGetValue(id, out var user) ? user : null;

        public void Create(User user) => _store[user.Id] = user;

        public void Update(User user) => _store[user.Id] = user;

        public bool Delete(Guid id) => _store.TryRemove(id, out _);
    }
}
