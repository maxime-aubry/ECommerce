namespace Catalog.Infrastructure.Settings
{
    public class DatabaseSettings : MongoDbSettings
    {
        public required string BrandCollectionName { get; set; }
        public required string TypeCollectionName { get; set; }
        public required string ProductCollectionName { get; set; }
    }
}
