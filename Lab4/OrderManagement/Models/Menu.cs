namespace OrderManagement.Models;

public class Menu
{
    private static Menu? _instance;   // nullable để tránh warning

    public static Menu Instance => _instance ??= new Menu(); // khởi tạo lazy

    private Menu()
    {
        Dishes = new List<Dish>();
    }

    public List<Dish> Dishes { get; }
}

