
using ConsoleApp8.Data;
using ConsoleApp8.Controllers;
using ConsoleApp8.Repositories;
using ConsoleApp8.View; 

public static class MenuView
{
    
    private static readonly ScuolaDbContext dbContext = new ScuolaDbContext();

    
    private static readonly IStudenteRepository studenteRepo = new StudenteRepository(dbContext);
    private static readonly IProfessoreRepository professoreRepo = new ProfessoreRepository(dbContext);
    private static readonly ICorsoRepository corsoRepo = new CorsoRepository(dbContext);

    
    private static readonly StudenteController studenteController = new StudenteController(studenteRepo);
    private static readonly ProfessoreController professoreController = new ProfessoreController(professoreRepo);
    private static readonly CorsoController corsoController = new CorsoController(corsoRepo);

    

    public static void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==============================");
            Console.WriteLine("    M E N U   P R I N C I P A L E   ");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Gestione Studenti");
            Console.WriteLine("2. Gestione Professori");
            Console.WriteLine("3. Gestione Corsi");
            Console.WriteLine("4. Esci");
            Console.Write("\nSelezione: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                   
                    case 1: StudenteView.Show(studenteController); break;
                    case 2: ProfessoreView.Show(professoreController); break;
                    case 3: CorsoView.Show(corsoController, professoreController, studenteController); break;
                    case 4: return;
                    default: Console.WriteLine("Selezione non valida."); Console.ReadKey(); break;
                }
            }
            else { Console.WriteLine("Input non valido."); Console.ReadKey(); }
        }
    }
}