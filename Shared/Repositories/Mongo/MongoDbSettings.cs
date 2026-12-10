namespace Catalog.Infrastructure.Settings
{
    public abstract class MongoDbSettings
    {
        public required string ConnectionString { get; set; }
        public required string DatabaseName { get; set; }
    }
}
