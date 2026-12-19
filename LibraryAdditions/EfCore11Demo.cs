using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ModernDotNET.LibraryAdditions;

internal class EfCore11Demo : MainDemo
{
    public class Blog
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<Post> Posts { get; set; } = [];
    }

    public class Post
    {
        public int Id { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
    }

    public class Invoice
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
    }

    private class DemoContext(DbContextOptions<DemoContext> options) : DbContext(options)
    {
        public DbSet<Blog> Blogs => Set<Blog>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
    }

    public async Task RunAsync()
    {
        var showSql = false;
        var options = new DbContextOptionsBuilder<DemoContext>()
            .UseSqlite("Data Source=:memory:")
            .LogTo(message => { if (showSql) Console.WriteLine(message); }, [RelationalEventId.CommandExecuted])
            .Options;

        await using var context = new DemoContext(options);
        await context.Database.OpenConnectionAsync();
        await context.Database.EnsureCreatedAsync();

        context.Blogs.AddRange(
            new Blog { Name = "C#", Posts = [new Post(), new Post()] },
            new Blog { Name = ".NET", Posts = [new Post()] });
        context.Orders.AddRange(new Order { Id = 1 }, new Order { Id = 2 });
        context.Invoices.AddRange(new Invoice { Id = 1, OrderId = 1 }, new Invoice { Id = 2, OrderId = 3 });
        await context.SaveChangesAsync();
        showSql = true;

        // Translates to ORDER BY ... DESC with a provider-specific row limit.
        Blog? topBlog = await context.Blogs
            .MaxByAsync(b => b.Posts.Count);
        Console.WriteLine($"Blog with most posts: {topBlog?.Name}");

        // Translates to a SQL FULL OUTER JOIN
        var report = await context.Orders
            .FullJoin(
                context.Invoices,
                order => order.Id,
                invoice => invoice.OrderId,
                (order, invoice) => new { Order = order, Invoice = invoice })
            .ToListAsync();

        foreach (var row in report)
        {
            Console.WriteLine($"Order: {row.Order?.Id.ToString() ?? "(none)"}, Invoice: {row.Invoice?.Id.ToString() ?? "(none)"}");
        }

        EndDemo();
    }
}
