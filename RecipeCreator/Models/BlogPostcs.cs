namespace RecipeCreator.Models
{
    // this model is used to store the blog posts in the database
    public class BlogPost
    {
        public int BlogPostID { get; set; }
        public string Username { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime DatePosted { get; set; }
    }
}
