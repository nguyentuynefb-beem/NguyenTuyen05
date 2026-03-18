using NguyenTuyen05.Models;

namespace NguyenTuyen05.Data
{
    public class SeedData
    {
        //Gia lap co so du lieu cho danh muc san pham (category)
        public static List<Category> Categories = new List<Category>
        {
            new Category { CategoryId = 1, CategoryName = "Phone" },
            new Category { CategoryId = 2, CategoryName = "Laptop" },
            new Category { CategoryId = 3, CategoryName = "Tablet" },
        };
        // Gia lap csdl cho san pham (product)
        public static List<Product> Products = new List<Product>
        {
            new Product{ProductId=1, ProductName="Laptop", ProductPrice=999.99m, CategoryId=1 },
            new Product{ProductId=2, ProductName="Smartphone", ProductPrice=499.99m, CategoryId=1 },
            new Product{ProductId=3, ProductName="Novel", ProductPrice=19.99m, CategoryId=2 },
            new Product{ProductId=4, ProductName="T-Shirt", ProductPrice=9.99m, CategoryId=3 }
        };
    };
}
