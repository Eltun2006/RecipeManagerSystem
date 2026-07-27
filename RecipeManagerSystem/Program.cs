namespace RecipeManagerSystem
{




    public class Program
    {

            static void Main(string[] args)
            {

                Recipe r = new Recipe()
                {
 
                    Name = "Recipe1",
                    Category = "CAtegory1",
                    CookTime = DateTime.Now,
                    Rating = 5
                };

                Recipe r2 = new Recipe()
                { 
                    Name = "Recipe2",
                    Category = "CAtegory2",
                    CookTime = DateTime.Now,
                    Rating = 5
                };

                RecipeManager r1 = new RecipeManager();
                r1.AddRecipe(r);
                r1.AddRecipe(r2);

            //r1.ShowAll();

            //Console.WriteLine(r1.SerachById(2));
            bool isTrue = true;
                while(isTrue)
                {
                Console.WriteLine("=======Resept sistemine xos gelmisiniz!");
                Console.WriteLine("1) Yeni recept elave etmek,\n" +
                    "2) Hamsini gostermek,\n" +
                    "3)ID ile axtaris,\n" +
                    "4)Update elemek,\n" +
                    "5)Silmek\n" +
                    "6)Cixis\n" +
                    "=========================\n");

                int secim = int.Parse(Console.ReadLine());

                switch (secim)
                {
                    case 1:
                        //Console.WriteLine("ID daxil edin: ")
                        //r1.AddRecipe();
                        break;
                    case 2:
                        r1.ShowAll();
                        break;
                    case 3:
                        r1.ShowAll();
                        Console.Write("\nZehmet olmasa, Secim edin: ");
                        Guid id = Guid.Parse(Console.ReadLine());
                        r1.SerachById(id);
                        break;
                    case 4:
                        //r1.UpdateByID(1, "aaa", "aaaa", DateTime.Now, 6);
                        break;
                    case 5:
                        //r1.DeleteById(1);
                        break;
                    case 6:
                        isTrue = false;
                        break;
                        
                    default:
                        break;
                }

            }

        }
        
    }
}
