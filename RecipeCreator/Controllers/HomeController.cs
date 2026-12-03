using Microsoft.AspNetCore.Mvc;
using RecipeCreator.Models;
using RecipeCreator.Data;
using System.Diagnostics;

namespace RecipeCreator.Controllers
{
    public class HomeController : Controller
    {
        // allows us to access the database context
        private BlogContext _context;

        public HomeController(BlogContext context)
        {
            _context = context;
        }

        // this is a list of recipes that will be used to match the user's selected ingredients, serving size, difficulty, and restrictions
        private List<Recipe> recipes = new List<Recipe>()
        {
            new Recipe
            {
                RecipeID = 1,
                Name = "Spaghetti Bolognese",
                Ingredients = new List<string> { "Spaghetti", "Ground Beef", "Tomato Sauce", "Onion", "Garlic" },
                Instructions = new List<string> { "Cook spaghetti according to package instructions.", "In a separate pan, cook ground beef until browned.", "Add chopped onion and garlic to the beef and cook until softened.", "Pour in tomato sauce and simmer for 15 minutes.", "Serve sauce over cooked spaghetti." },
                Difficulty = "Medium",
                Restrictions = "None",
                ServingSize = 4
            },

            new Recipe
            {
                RecipeID = 2,
                Name = "Chicken Stir-Fry",
                Ingredients = new List<string> { "Chicken Breast", "Bell Peppers", "Broccoli", "Soy Sauce", "Garlic" },
                Instructions = new List<string> { "Cut chicken breast into thin strips.", "Heat oil in a pan and cook chicken until no longer pink.", "Add chopped bell peppers and broccoli to the pan and stir-fry for 5 minutes.", "Add soy sauce and minced garlic, and cook for another 2 minutes.", "Serve hot over rice or noodles." },
                Difficulty = "Intermediate",
                Restrictions = "None",
                ServingSize = 3
            },

            new Recipe
            {
                RecipeID = 3,
                Name = "Vegetable Curry",
                Ingredients = new List<string> { "Potatoes", "Carrots", "Peas", "Coconut Milk", "Curry Powder" },
                Instructions = new List<string> { "Peel and chop potatoes and carrots into bite-sized pieces.", "In a large pot, heat oil and sauté chopped onions until translucent.", "Add curry powder and cook for 1 minute.", "Add chopped potatoes, carrots, and peas to the pot and stir well.", "Pour in coconut milk and simmer for 20 minutes or until vegetables are tender.", "Serve hot with rice or naan bread." },
                Difficulty = "Medium",
                Restrictions = "None",
                ServingSize = 4
            },

            new Recipe
            {
                RecipeID = 4,
                Name = "Pancakes",
                Ingredients = new List<string> { "Flour", "Milk", "Eggs", "Baking Powder", "Sugar" },
                Instructions = new List<string> { "In a bowl, mix flour, baking powder, and sugar.", "In another bowl, whisk together milk and eggs.", "Combine wet and dry ingredients and stir until smooth.", "Heat a non-stick pan over medium heat and pour in batter to form pancakes.", "Cook until bubbles form on the surface, then flip and cook the other side until golden brown.", "Serve with syrup or your favorite toppings." },
                Difficulty = "Intermediate",
                Restrictions = "None",
                ServingSize = 4
            },

            new Recipe
            {
                RecipeID = 5,
                Name = "Beef Tacos",
                Ingredients = new List<string> { "Ground Beef", "Taco Shells", "Lettuce", "Cheddar Cheese", "Salsa" },
                Instructions = new List<string> { "Cook ground beef in a pan until browned.", "Warm taco shells in the oven or microwave.", "Fill each taco shell with cooked beef, shredded lettuce, and grated cheddar cheese.", "Top with salsa and any other desired toppings.", "Serve immediately." },
                Difficulty = "Intermediate",
                Restrictions = "None",
                ServingSize = 4
            },

            new Recipe
            {
                RecipeID = 6,
                Name = "Chocolate Chip Cookies",
                Ingredients = new List<string> { "Flour", "Sugar", "Butter", "Eggs", "Chocolate Chips" },
                Instructions = new List<string> { "Preheat oven to 350°F (175°C).", "In a bowl, cream together butter and sugar until light and fluffy.", "Beat in eggs one at a time.", "Gradually add flour and mix until combined.", "Stir in chocolate chips.", "Drop spoonfuls of dough onto a baking sheet and bake for 10-12 minutes or until golden brown.", "Allow cookies to cool before serving." },
                Difficulty = "Intermediate",
                Restrictions = "None",
                ServingSize = 4
            },

            new Recipe
            {
                RecipeID = 7,
                Name = "Vegan Lentil Soup",
                Ingredients = new List<string> { "Lentils", "Carrots", "Celery", "Onion", "Garlic", "Vegetable Broth" },
                Instructions = new List<string> { "Rinse lentils and set aside.", "In a large pot, heat oil and sauté chopped onions, carrots, celery, and garlic until softened.", "Add lentils and vegetable broth to the pot.", "Bring to a boil, then reduce heat and simmer for 30-40 minutes or until lentils are tender.", "Season with salt, pepper, and any desired herbs or spices.", "Serve hot." },
                Difficulty = "Easy",
                Restrictions = "Vegan",
                ServingSize = 4
            },

            new Recipe
            {
                RecipeID = 8,
                Name = "Vegetarian Chili",
                Ingredients = new List<string> { "Kidney Beans", "Black Beans", "Corn", "Bell Peppers", "Onion", "Garlic", "Tomato Sauce" },
                Instructions = new List<string> { "In a large pot, heat oil and sauté chopped onions, bell peppers, and garlic until softened.", "Add kidney beans, black beans, corn, and tomato sauce to the pot.", "Season with chili powder, cumin, salt, and pepper.", "Bring to a boil, then reduce heat and simmer for 20-30 minutes.", "Serve hot with rice or cornbread." },
                Difficulty = "Medium",
                Restrictions = "Vegetarian",
                ServingSize = 4
            },

            new Recipe
            {
                RecipeID = 9,
                Name = "Gluten-Free Banana Bread",
                Ingredients = new List<string> { "Gluten-Free Flour", "Bananas", "Sugar", "Eggs", "Baking Soda", "Vanilla Extract" },
                Instructions = new List<string> { "Preheat oven to 350°F (175°C).", "In a bowl, mash ripe bananas.", "Add sugar, eggs, and vanilla extract to the mashed bananas and mix well.", "In another bowl, combine gluten-free flour and baking soda.", "Gradually add the dry ingredients to the wet ingredients and mix until combined.", "Pour batter into a greased loaf pan and bake for 50-60 minutes or until a toothpick inserted into the center comes out clean.", "Allow bread to cool before slicing and serving." },
                Difficulty = "Easy",
                Restrictions = "Gluten-Free",
                ServingSize = 8
            },

            new Recipe{
                RecipeID = 10,
                Name = "Dairy-Free Smoothie",
                Ingredients = new List<string> { "Almond Milk", "Banana", "Berries", "Spinach", "Chia Seeds" },
                Instructions = new List<string> { "In a blender, combine almond milk, banana, berries, spinach, and chia seeds.", "Blend until smooth.", "Pour into a glass and serve immediately." },
                Difficulty = "Easy",
                Restrictions = "Dairy-Free",
                ServingSize = 2
            }
        };

        public IActionResult Index()
        {
            return View(new List<Recipe>());
        }

        // this method is called when the user submits the form on the index page with their selected ingredients, serving size, difficulty, and restrictions
        [HttpPost]
        public IActionResult Index(List<string> selectedIngredients, int servingSize, string difficulty, string restrictions)
        {
            // make sure the selectedIngredients list is not null or empty
            if (selectedIngredients == null || selectedIngredients.Count == 0)
            {
                return View(new List<Recipe>());
            }

            // find a recipe that contains at least one of the selected ingredients
            var matchingRecipe = recipes
                .Where(recipe => recipe.Ingredients.Any(recipeIngredient => selectedIngredients.Any(selected =>
                recipeIngredient.Contains(selected, StringComparison.OrdinalIgnoreCase) ||
                selected.Contains(recipeIngredient, StringComparison.OrdinalIgnoreCase))))
                .ToList();

            // filter by serving size if specified
            matchingRecipe = matchingRecipe
                .Where(recipe => recipe.ServingSize == servingSize)
                .ToList();

            // filter recipes by difficulty if specified
            if (!string.IsNullOrEmpty(difficulty))
            {
                matchingRecipe = matchingRecipe
                    .Where(recipe => recipe.Difficulty == difficulty)
                    .ToList();
            }

            // filter recipes by restrictions if specified
            if (restrictions != "None")
            {
                matchingRecipe = matchingRecipe
                    .Where(recipe => recipe.Restrictions == restrictions)
                    .ToList();
            }

            ViewBag.SelectedIngredients = selectedIngredients;

            return View(matchingRecipe);
        }
        public IActionResult CookingTips()
        {
            return View();
        }
        public IActionResult Blog()
        {
            // this retrieves the blog posts from the database and orders them by date posted in descending order, so the most recent posts appear first
            var blogPosts = _context.BlogPosts.OrderByDescending(post => post.DatePosted).ToList();

            return View(blogPosts);
        }

        [HttpPost]
        public IActionResult Blog(string message)
        {
            // makes sure that the message is not empty or null before saving it to the database
            if (string.IsNullOrWhiteSpace(message))
            {
                return RedirectToAction("Blog");
            }

            string guestToken = Request.Cookies["GuestToken"];

            var guestUser = _context.GuestUsers.FirstOrDefault(u => u.GuestToken.ToString() == guestToken);

            // if the guest token is not found in the cookies, redirect to the blog page without saving the post 
            if (guestUser == null)
            {
                int guestNumber = _context.GuestUsers.Count() + 1;

                string username;

                if (guestNumber == 1)
                {
                    username = "Guest";
                }
                else
                {
                    username = $"Guest{guestNumber}";
                }

                guestUser = new GuestUser
                {
                    GuestToken = new Random().Next(100000, 999999),
                    Username = username
                }; 

                _context.GuestUsers.Add(guestUser);
            }

            // create a new blog post with the message, username, and current date
            BlogPost newPost = new BlogPost
            {
                Message = message,
                Username = guestUser.Username,
                DatePosted = DateTime.Now
            };

            _context.BlogPosts.Add(newPost);
            _context.SaveChanges();

            // use cookies to remember the guest token for future posts
            Response.Cookies.Append("GuestToken", guestUser.GuestToken.ToString(), new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                Expires = DateTimeOffset.UtcNow.AddDays(30) // set the cookie to expire in 30 days
            });

            return RedirectToAction("Blog");
        }
        public IActionResult RecipeManagement()
        {
            return View();
        }
        public IActionResult AddRecipe()
        {
            return View();
        }
    }
}
