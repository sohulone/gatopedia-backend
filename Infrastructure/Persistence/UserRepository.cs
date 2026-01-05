using Domain.Entities;
using Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Domain.Interfaces;

namespace Infrastructure.Persistence;

// MongoDB entity mapping
internal class UserDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("favoriteBreed")]
    public string FavoriteBreed { get; set; } = string.Empty;

    [BsonElement("avatar")]
    public string Avatar { get; set; } = string.Empty;

    [BsonElement("password")]
    public string Password { get; set; } = string.Empty;
}

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<UserDocument> _usersCollection;

    public UserRepository(IOptions<MongoDbSettings> mongoDbSettings, IMongoClient mongoClient)
    {
        var database = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
        _usersCollection = database.GetCollection<UserDocument>(mongoDbSettings.Value.UsersCollectionName);

        // Create unique index on email
        var indexKeysDefinition = Builders<UserDocument>.IndexKeys.Ascending(user => user.Email);
        var indexOptions = new CreateIndexOptions { Unique = true };
        var indexModel = new CreateIndexModel<UserDocument>(indexKeysDefinition, indexOptions);
        _usersCollection.Indexes.CreateOneAsync(indexModel);
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        var document = await _usersCollection.Find(u => u.Id == id).FirstOrDefaultAsync();
        return document != null ? MapToDomain(document) : null;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var document = await _usersCollection.Find(u => u.Email == email).FirstOrDefaultAsync();
        return document != null ? MapToDomain(document) : null;
    }

    public async Task<User> CreateAsync(User user)
    {
        var document = MapToDocument(user);
        await _usersCollection.InsertOneAsync(document);
        return MapToDomain(document);
    }

    public async Task<User> UpdateAsync(User user)
    {
        var document = MapToDocument(user);
        await _usersCollection.ReplaceOneAsync(u => u.Id == user.Id, document);
        return MapToDomain(document);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _usersCollection.DeleteOneAsync(u => u.Id == id);
        return result.DeletedCount > 0;
    }

    private static User MapToDomain(UserDocument document)
    {
        return new User
        {
            Id = document.Id,
            Email = document.Email,
            Name = document.Name,
            FavoriteBreed = document.FavoriteBreed,
            Avatar = document.Avatar,
            Password = document.Password
        };
    }

    private static UserDocument MapToDocument(User user)
    {
        return new UserDocument
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            FavoriteBreed = user.FavoriteBreed,
            Avatar = user.Avatar,
            Password = user.Password
        };
    }
}
