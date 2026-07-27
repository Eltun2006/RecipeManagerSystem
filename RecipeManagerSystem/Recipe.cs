using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeManagerSystem
{
    public class Recipe
    {

        public Guid ID { get; set; } = Guid.NewGuid();
        public string? Name { get; set; }
        public string? Category { get; set; }
        public DateTime CookTime { get; set; }
        public int Rating { get; set; }

        public Recipe()
        {

        }

        public Recipe(  string? name, string? category, DateTime cookTime, int rating)
        {
 
            Name = name;
            Category = category;
            CookTime = cookTime;
            Rating = rating;
        }

        public override string ToString()
        {
            return $"Ad: {Name}, Kateqorya: {Category}, Tarix: {CookTime}, Reytin: {Rating}";
        }

    }
}
