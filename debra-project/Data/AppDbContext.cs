using debra_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Text;

namespace debra_project.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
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
            modelBuilder.Entity<Rating>()
                .Property(rating => rating.RatingValue)
                .HasColumnName("rating");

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

            modelBuilder.Entity<Product>().Property(product => product.Price).HasPrecision(10, 2);
            modelBuilder.Entity<Order>().Property(order => order.TotalPrice).HasPrecision(10, 2);
            modelBuilder.Entity<Order>().Property(order => order.Discount).HasPrecision(5, 2);
            modelBuilder.Entity<OrderProduct>().Property(item => item.Price).HasPrecision(10, 2);
            modelBuilder.Entity<OrderProduct>().Property(item => item.Discount).HasPrecision(5, 2);
            modelBuilder.Entity<Product>().Property(product => product.ImageUrl).HasMaxLength(2048);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    property.SetColumnName(ToSnakeCase(property.Name));
                }
            }

            modelBuilder.Entity<Rating>().Property(rating => rating.RatingValue).HasColumnName("rating");
        }

        private static string ToSnakeCase(string value)
        {
            StringBuilder result = new System.Text.StringBuilder(value.Length + 4);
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
