namespace RecipeCreator.Models
{
    // this model is used to store guest user information in the database
    public class GuestUser
    {
        public int GuestUserID { get; set; }
        public int GuestToken { get; set; }
        public string Username { get; set; } = "";
    }
}
