using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeManagerSystem
{
    public class RecipeManager
    {
        public List<Recipe> Recipe { get; set; } = new List<Recipe>();

        public void AddRecipe(Recipe newrec)
        {
            for (int i = 0; i < Recipe.Count; i++)
            {
                if(newrec.ID == Recipe[i].ID)
                {
                    throw new Exception("Bele bir resept artiq movcuddur");

                }

            }

            Recipe.Add(newrec);

        }

        public void ShowAll()
        {
            Recipe.ForEach(x => Console.WriteLine($"Ad: {x.Name}, Tarix: {x.CookTime}, Kateqorya: {x.Category}, Reyting: {x.Rating}"));
        }

        public string SerachById(Guid ID)
        {
            Recipe r = Recipe.FirstOrDefault(x => x.ID == ID);
            if (r != null)
                return $"Ad: {r.Name}, Vaxt: {r.CookTime}, Kateqorya: {r.Category}";
            return null;
        }

        public string UpdateByID(Guid ID, string name, string category, DateTime cookingtime, int rating)
        {
            Recipe r = Recipe.FirstOrDefault(x => x.ID == ID);

            if (r != null)
            {
                r = new Recipe()
                {
                    Name = name,
                    Category = category,
                    CookTime = cookingtime,
                    Rating = rating
                };

                return $"Ad: {r.Name}, Vaxt: {r.CookTime}, Kateqorya: {r.Category}";

            }


            return null;

        }

        public void DeleteById(Guid ID)
        {

            Recipe r = Recipe.FirstOrDefault(x => x.ID == ID);

            if (r != null)
            {
                Recipe.Remove(r);
                Console.WriteLine("Ugurla silindi");
            }

            else
                Console.WriteLine("Bele bir Recept yoxdur!");
        }
        public void SortByCookingTime()
        {
            var sortedRecipes = Recipe.OrderBy(x => x.CookTime).ToList();
            Console.WriteLine("Bişmə vaxtına görə çeşidləndi:");
            sortedRecipes.ForEach(x => Console.WriteLine($"Ad: {x.Name}, Vaxt: {x.CookTime}, Kateqoriya: {x.Category}, Reytinq: {x.Rating}"));
        }
        public void SortByRating()
        {
            var sortedRecipes = Recipe.OrderByDescending(x => x.Rating).ToList();
            Console.WriteLine("Reytinqə görə çeşidləndi:");
            sortedRecipes.ForEach(x => Console.WriteLine($"Ad: {x.Name}, Reytinq: {x.Rating}, Vaxt: {x.CookTime}, Kateqoriya: {x.Category}"));
        }

        public void FilterByCategory(string category)
        {
            var filteredRecipes = Recipe.Where(x => x.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

            if (filteredRecipes.Count > 0)
            {
                Console.WriteLine($"'{category}' kateqoriyası üzrə reseptlər:");
                filteredRecipes.ForEach(x => Console.WriteLine($"Ad: {x.Name}, Vaxt: {x.CookTime}, Reytinq: {x.Rating}"));
            }
            else
            {
                Console.WriteLine("Bu kateqoriyada resept tapılmadı.");
            }
        }

        public double GetAverageRating()
        {
            if (Recipe.Count == 0) return 0;
            return Recipe.Average(x => x.Rating);



        }

        public int GetRecipeCount()
        {
            return Recipe.Count;
        }


    }

}
