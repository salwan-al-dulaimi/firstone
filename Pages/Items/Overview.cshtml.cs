using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using firstone.Models;

namespace firstone.Pages.Items;

public class ItemsModel : PageModel
{
    public List<Item> Items { get; set; }

    public void OnGet()
    {
        Items = new List<Item>
        {
            new Item { Id = 1, Name = "Laptop", Price = 1200 },
            new Item { Id = 2, Name = "Mouse", Price = 25 },
            new Item { Id = 3, Name = "Keyboard", Price = 50 }
        };
    }
}


