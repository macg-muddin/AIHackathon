namespace UserManagement.Infrastructure.Settings
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = "mongodb://localhost:27017";
        public string DatabaseName { get; set; } = "UserManagementDb";
        public string UsersCollectionName { get; set; } = "Users";
    }
}
