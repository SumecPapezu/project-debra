using debra_project.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace debra_project.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        // DbSets expose the database tables to the rest of the application.
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Colour> Colours => Set<Colour>();
        public DbSet<Size> Sizes => Set<Size>();
        public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<ProductTag> ProductTags => Set<ProductTag>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
        public DbSet<Rating> Ratings => Set<Rating>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map each entity to its existing database table.
            modelBuilder.Entity<Role>().ToTable("roles");
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Employee>().ToTable("employees");
            modelBuilder.Entity<Address>().ToTable("addresses");
            modelBuilder.Entity<Product>().ToTable("products");
            modelBuilder.Entity<Colour>().ToTable("colours");
            modelBuilder.Entity<Size>().ToTable("sizes");
            modelBuilder.Entity<ProductVariant>().ToTable("product_variants");
            modelBuilder.Entity<Tag>().ToTable("tags");
            modelBuilder.Entity<ProductTag>().ToTable("products_tags");
            modelBuilder.Entity<Category>().ToTable("categories");
            modelBuilder.Entity<ProductCategory>().ToTable("products_categories");
            modelBuilder.Entity<Rating>().ToTable("ratings");
            modelBuilder.Entity<Order>().ToTable("orders");
            modelBuilder.Entity<OrderProduct>().ToTable("orders_products");

            // Configure foreign-key relationships
            modelBuilder.Entity<Employee>()
                .HasOne(employee => employee.Role)
                .WithMany(role => role.Employees)
                .HasForeignKey(employee => employee.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Address>()
                .HasOne(address => address.User)
                .WithMany(user => user.Addresses)
                .HasForeignKey(address => address.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Address>()
                .HasOne(address => address.Employee)
                .WithMany(employee => employee.Addresses)
                .HasForeignKey(address => address.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // A product variant belongs to a product colour and size.
            modelBuilder.Entity<ProductVariant>()
                .HasOne(variant => variant.Product)
                .WithMany(product => product.Variants)
                .HasForeignKey(variant => variant.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductVariant>()
                .HasOne(variant => variant.Colour)
                .WithMany(colour => colour.Variants)
                .HasForeignKey(variant => variant.ColourId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductVariant>()
                .HasOne(variant => variant.Size)
                .WithMany(size => size.Variants)
                .HasForeignKey(variant => variant.SizeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Join products to their tags.
            modelBuilder.Entity<ProductTag>()
                .HasOne(productTag => productTag.Product)
                .WithMany(product => product.ProductTags)
                .HasForeignKey(productTag => productTag.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductTag>()
                .HasOne(productTag => productTag.Tag)
                .WithMany(tag => tag.ProductTags)
                .HasForeignKey(productTag => productTag.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            // Join products to categories
            modelBuilder.Entity<ProductCategory>()
                .HasKey(productCategory => productCategory.ProductCategoryId);
            modelBuilder.Entity<ProductCategory>()
                .Property(productCategory => productCategory.ProductCategoryId)
                .ValueGeneratedOnAdd();
            modelBuilder.Entity<ProductCategory>()
                .HasOne(productCategory => productCategory.Product)
                .WithMany(product => product.ProductCategories)
                .HasForeignKey(productCategory => productCategory.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductCategory>()
                .HasOne(productCategory => productCategory.Category)
                .WithMany(category => category.ProductCategories)
                .HasForeignKey(productCategory => productCategory.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Connect ratings to the product and user
            modelBuilder.Entity<Rating>()
                .HasOne(rating => rating.Product)
                .WithMany(product => product.Ratings)
                .HasForeignKey(rating => rating.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Rating>()
                .HasOne(rating => rating.User)
                .WithMany(user => user.Ratings)
                .HasForeignKey(rating => rating.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // The database column uses "rating" instead of "rating_value".
            modelBuilder.Entity<Rating>()
                .Property(rating => rating.RatingValue)
                .HasColumnName("rating");

            // An order belongs to a user and an address
            modelBuilder.Entity<Order>()
                .HasOne(order => order.Address)
                .WithMany(address => address.Orders)
                .HasForeignKey(order => order.AddressId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Order>()
                .HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Each order line refers to an order and a product variant.
            modelBuilder.Entity<OrderProduct>()
                .HasOne(orderProduct => orderProduct.Order)
                .WithMany(order => order.OrderProducts)
                .HasForeignKey(orderProduct => orderProduct.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderProduct>()
                .HasOne(orderProduct => orderProduct.ProductVariant)
                .WithMany(variant => variant.OrderProducts)
                .HasForeignKey(orderProduct => orderProduct.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Use snake_case database column names for all properties.
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    property.SetColumnName(ToSnakeCase(property.Name));
                }
            }

            modelBuilder.Entity<Rating>().Property(rating => rating.RatingValue).HasColumnName("rating");
        }

        // Convert a property name to snake_case
        private static string ToSnakeCase(string value)
        {
            StringBuilder result = new StringBuilder(value.Length + 4);
            for (int index = 0; index < value.Length; index++)
            {
                char character = value[index];
                if (char.IsUpper(character) && index > 0)
                {
                    result.Append('_');
                }
                result.Append(char.ToLowerInvariant(character));
            }

            return result.ToString();
        }
    }
}
