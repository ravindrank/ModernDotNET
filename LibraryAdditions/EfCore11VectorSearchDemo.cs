// EF Core 11: Vector Search(VectorSearch & Unprojected Vectors)
// SqlVector<T> columns are no longer loaded by default when querying entities—saving bandwidth
// by keeping large embeddings on the database server unless explicitly projected.
// You can also run approximate nearest neighbor(ANN) searches using SQL Server's VECTOR_SEARCH()
// https://learn.microsoft.com/en-us/ef/core/providers/sql-server/vector-search

using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModernDotNET.LibraryAdditions;

internal class EfCore11VectorSearchDemo : MainDemo
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";

        [Column(TypeName = "vector(4)")]
        public SqlVector<float> Embedding { get; set; }
    }

    private class DemoContext(DbContextOptions<DemoContext> options) : DbContext(options)
    {
        public DbSet<Article> Articles => Set<Article>();
    }

    public new void Run()
    {
        var options = new DbContextOptionsBuilder<DemoContext>()
            .UseSqlServer("Server=(local);Database=VectorSearchDemo;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        using var context = new DemoContext(options);
        SqlVector<float> queryVector = new(new float[] { 0.1f, 0.2f, 0.3f, 0.4f });

        // Generate SQL for SQL Server 2025 vector search without requiring a database connection.
#pragma warning disable EF9105
        var sql = context.Articles
            .VectorSearch(a => a.Embedding, queryVector, "cosine")
            .OrderBy(result => result.Distance)
            .Select(result => new { Article = result.Value, result.Distance })
            .Take(5)
            .WithApproximate()
            .ToQueryString();
#pragma warning restore EF9105

        Console.WriteLine(sql);
        EndDemo();
    }
}

