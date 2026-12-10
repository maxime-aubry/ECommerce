using Catalog.Core.Entities;
using Catalog.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Text.Json;

namespace Catalog.Infrastructure.Data
{
    public class DatabaseSeeder
    {
        private static readonly string SeedBasePath = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData");

        public static async Task SeedAsync(IMongoClient client, IOptions<DatabaseSettings> options)
        {
            IMongoDatabase? db = client.GetDatabase(options.Value.DatabaseName);
            IMongoCollection<ProductBrand>? brands = db.GetCollection<ProductBrand>(options.Value.BrandCollectionName);
            IMongoCollection<ProductType>? types = db.GetCollection<ProductType>(options.Value.TypeCollectionName);
            IMongoCollection<Product>? products = db.GetCollection<Product>(options.Value.ProductCollectionName);

            // Seed Product Brands
            List<ProductBrand>? brandList = new List<ProductBrand>();
            List<ProductType>? typeList = new List<ProductType>();
            List<Product>? productList = new List<Product>();

            if ((await brands.CountDocumentsAsync(_ => true) == 0))
            {
                brandList = await GetItemsFromJsonFile<ProductBrand>("brands.json");
                await brands.InsertManyAsync(brandList);
            }
            else
            {
                brandList = await brands.Find(_ => true).ToListAsync();
            }

            if ((await types.CountDocumentsAsync(_ => true) == 0))
            {
                typeList = await GetItemsFromJsonFile<ProductType>("types.json");
                await types.InsertManyAsync(typeList);
            }
            else
            {
                typeList = await types.Find(_ => true).ToListAsync();
            }

            if ((await products.CountDocumentsAsync(_ => true) == 0))
            {
                productList = await GetItemsFromJsonFile<Product>("products.json");
                foreach (Product product in productList)
                {
                    // Use the persisted references, including their generated MongoDB IDs.
                    product.Brand = brandList.Single(brand => brand.Name == product.Brand.Name);
                    product.Type = typeList.Single(type => type.Name == product.Type.Name);

                    // Default Created Date if not set
                    if (product.CreatedDate == default)
                    {
                        product.CreatedDate = DateTime.UtcNow;
                    }
                }
                await products.InsertManyAsync(productList);
            }
        }

        private static async Task<List<TItem>> GetItemsFromJsonFile<TItem>(string path)
            where TItem : class
        {
            string? brandData = await File.ReadAllTextAsync(Path.Combine(SeedBasePath, path));
            List<TItem>? items = JsonSerializer.Deserialize<List<TItem>>(brandData);
            return items ?? new List<TItem>();
        }
    }
}
