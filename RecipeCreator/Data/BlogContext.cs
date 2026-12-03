using Microsoft.EntityFrameworkCore;
using RecipeCreator.Models;

namespace RecipeCreator.Data
{
    public class BlogContext : DbContext
    {
        // this is the contstructor for the BlogContext class. It takes in DbContextOptions and passes it to the base class constructor.
        public BlogContext(DbContextOptions<BlogContext> options) : base(options)
        {
        }

        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<GuestUser> GuestUsers  { get; set; }
    }
}
