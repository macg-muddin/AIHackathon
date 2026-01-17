using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using UserManagement.Application.Abstractions;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Settings;

namespace UserManagement.Infrastructure.Persistence
{
    public class MongoUserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public MongoUserRepository(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _users = database.GetCollection<User>(settings.Value.UsersCollectionName);

            try
            {
                _users.Indexes.CreateOne(new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.Email),
                    new CreateIndexOptions { Unique = true, Name = "Unique_Email" }));

                _users.Indexes.CreateOne(new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.PhoneNumber),
                    new CreateIndexOptions { Unique = true, Sparse = true, Name = "Unique_Phone_Sparse" }));

                _users.Indexes.CreateOne(new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.Username),
                    new CreateIndexOptions { Unique = true, Sparse = true, Name = "Unique_Username_Sparse" }));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Index setup handled: {ex.Message}");
            }
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _users.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _users.Find(u => u.Email.ToLower() == email.ToLower() && !u.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            // Uniqueness must be checked across all active and non-deleted users. 
            // The prompt says "A user previously existed but was soft-deleted, registration with the same email/mobile is blocked"
            // So we check against ALL records regardless of IsDeleted? 
            // "Email must be unique across all active users (case-insensitive)"
            // "If a user previously existed but was soft-deleted, registration ... is blocked" 
            // This means we should check everything.
            return await _users.Find(u => u.Email.ToLower() == email.ToLower()).AnyAsync();
        }

        public async Task<bool> ExistsByUsernameAsync(string username)
        {
            return await _users.Find(u => u.Username.ToLower() == username.ToLower()).AnyAsync();
        }

        public async Task<User?> GetByPhoneAsync(string phone)
        {
            return await _users.Find(u => u.PhoneNumber == phone && !u.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<bool> ExistsByPhoneAsync(string phone)
        {
            return await _users.Find(u => u.PhoneNumber == phone).AnyAsync();
        }

        public async Task<User> AddAsync(User entity)
        {
            await _users.InsertOneAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(User entity)
        {
            var filter = Builders<User>.Filter.And(
                Builders<User>.Filter.Eq(u => u.Id, entity.Id),
                Builders<User>.Filter.Eq(u => u.Version, entity.Version)
            );

            entity.Version++;
            entity.UpdatedAt = DateTime.UtcNow;

            var result = await _users.ReplaceOneAsync(filter, entity);

            if (result.ModifiedCount == 0)
            {
                throw new Exception("Concurrency exception: The record has been modified by another process.");
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            // Soft delete
            var update = Builders<User>.Update
                .Set(u => u.IsDeleted, true)
                .Set(u => u.UpdatedAt, DateTime.UtcNow);

            await _users.UpdateOneAsync(u => u.Id == id, update);
        }
    }
}
