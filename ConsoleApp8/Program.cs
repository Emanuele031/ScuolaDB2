using ConsoleApp8.Data;
using ConsoleApp8.View;
using Microsoft.EntityFrameworkCore;    

public class Program
{
    public static void Main(string[] args)
    {
       
        using (var db = new ScuolaDbContext())
        {
            db.Database.Migrate(); 
        }

        
        MenuView.Show();
    }
}
