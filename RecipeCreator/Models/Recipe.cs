namespace RecipeCreator.Models
{
    // this model represents a recipe with its properties such as name, ingredients, instructions, difficulty level, serving size, and any dietary restrictions.
    public class Recipe
    {
        public int RecipeID { get; set; }
        public string Name { get; set; } = "";
        public List<string> Ingredients { get; set; } = new List<string>();

        public List<string> Instructions { get; set; } = new List<string>();

        public string Difficulty { get; set; } = "";

        public int ServingSize { get; set; }

        public string Restrictions { get; set; } = "";
    }
}
