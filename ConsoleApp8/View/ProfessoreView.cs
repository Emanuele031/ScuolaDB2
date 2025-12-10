using ConsoleApp8.Controllers;
using ConsoleApp8.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.View
{
    public static class ProfessoreView
    {
        public static void Show(ProfessoreController controller)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- GESTIONE PROFESSORI ---");
                Console.WriteLine("1. Aggiungi");
                Console.WriteLine("2. Visualizza Tutto");
                Console.WriteLine("3. Recupera per ID");
                Console.WriteLine("4. Modifica");
                Console.WriteLine("5. Elimina");
                Console.WriteLine("6. Torna al Menu Principale");
                Console.Write("\nSelezione: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1: Add(controller); break;
                        case 2: GetAll(controller); break;
                        case 3: GetId(controller); break;
                        case 4: Update(controller); break;
                        case 5: Delete(controller); break;
                        case 6: return;
                        default: Console.WriteLine("Selezione non valida."); break;
                    }
                }
                else { Console.WriteLine("Input non valido."); }

                Console.WriteLine("\nPremi un tasto per continuare...");
                Console.ReadKey();
            }
        }

       
        public static void Add(ProfessoreController controller)
        {
            Console.Write("Nome: "); string nome = Console.ReadLine();
            Console.Write("Cognome: "); string cognome = Console.ReadLine();
            Console.Write("Codice Fiscale: "); string cf = Console.ReadLine();

            controller.Add(new Professore { Nome = nome, Cognome = cognome, CodiceFiscale = cf });
            Console.WriteLine($" Professore {nome} {cognome} aggiunto con successo.");
        }

        
        public static void GetAll(ProfessoreController controller)
        {
            var professori = controller.GetAll();
            if (!professori.Any()) { Console.WriteLine("Nessun professore presente."); return; }

            Console.WriteLine("\n--- ELENCO PROFESSORI ---");
            foreach (var p in professori)
            {
                Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} {p.Cognome} | CF: {p.CodiceFiscale}");
                if (p.CorsiInsegnati.Any())
                {
                    Console.Write("    Corsi Insegnati: ");
                    Console.WriteLine(string.Join(", ", p.CorsiInsegnati.Select(c => c.Nome)));
                }
            }
        }

        
        public static void GetId(ProfessoreController controller)
        {
            Console.Write("Inserisci ID Professore: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var professore = controller.GetId(id);
                if (professore != null)
                {
                    Console.WriteLine($"\n--- DETTAGLIO ---");
                    Console.WriteLine($"ID: {professore.Id}, Nome: {professore.Nome} {professore.Cognome}");
                }
                else
                {
                    Console.WriteLine($" Professore con ID {id} non trovato.");
                }
            }
        }

        
        public static void Update(ProfessoreController controller)
        {
            Console.Write("Inserisci ID Professore da modificare: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var professore = controller.GetId(id);
                if (professore == null) { Console.WriteLine(" Professore non trovato."); return; }

                Console.WriteLine($"\nModifica Professore ID {professore.Id} ({professore.Nome} {professore.Cognome})");
                Console.Write($"Nuovo Nome (attuale: {professore.Nome}): ");
                professore.Nome = Console.ReadLine();
                Console.Write($"Nuovo Cognome (attuale: {professore.Cognome}): ");
                professore.Cognome = Console.ReadLine();

                controller.Update(professore);
                Console.WriteLine(" Professore aggiornato.");
            }
        }

        
        public static void Delete(ProfessoreController controller)
        {
            Console.Write("Inserisci ID Professore da eliminare: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var professore = controller.GetId(id);
                if (professore == null) { Console.WriteLine(" Professore non trovato."); return; }

                controller.Delete(id);
                Console.WriteLine($" Professore ID {id} eliminato con successo.");
            }
        }
    }
}
