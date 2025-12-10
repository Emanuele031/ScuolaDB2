using ConsoleApp8.Controllers;
using ConsoleApp8.Models;
using System;
using System.Collections.Generic;

namespace ConsoleApp8.View
{
    public static class StudenteView
    {
        public static void Show(StudenteController controller)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- GESTIONE STUDENTI ---");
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

        
        public static void Add(StudenteController controller)
        {
            Console.Write("Nome: "); string nome = Console.ReadLine();
            Console.Write("Cognome: "); string cognome = Console.ReadLine();
            Console.Write("Matricola: "); string matricola = Console.ReadLine();
            Console.Write("Età: ");
            if (!int.TryParse(Console.ReadLine(), out int eta))
            {
                Console.WriteLine(" Età non valida. Operazione annullata.");
                return;
            }

            controller.Add(new Studente { Nome = nome, Cognome = cognome, Matricola = matricola, Eta = eta });
            Console.WriteLine($" Studente {nome} {cognome} aggiunto con successo.");
        }

        
        public static void GetAll(StudenteController controller)
        {
            var studenti = controller.GetAll();
            if (!studenti.Any()) { Console.WriteLine("Nessun studente presente."); return; }

            Console.WriteLine("\n--- ELENCO STUDENTI ---");
            foreach (var s in studenti)
            {
                Console.WriteLine($"ID: {s.Id} | Nome: {s.Nome} {s.Cognome} | Età: {s.Eta}| Matricola: {s.Matricola}");
                if (s.IscrizioniCorsi.Any())
                {
                    Console.Write("    Corsi Iscritti: ");
                    Console.WriteLine(string.Join(", ", s.IscrizioniCorsi.Select(ic => ic.Corso.Nome)));
                }
            }
        }

        
        public static void GetId(StudenteController controller)
        {
            Console.Write("Inserisci ID Studente: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var studente = controller.GetId(id);
                if (studente != null)
                {
                    Console.WriteLine($"\n--- DETTAGLIO ---");
                    Console.WriteLine($"ID: {studente.Id}, Nome: {studente.Nome} {studente.Cognome}, Matricola: {studente.Matricola}");
                }
                else
                {
                    Console.WriteLine($" Studente con ID {id} non trovato.");
                }
            }
        }

        
        public static void Update(StudenteController controller)
        {
            Console.Write("Inserisci ID Studente da modificare: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var studente = controller.GetId(id);
                if (studente == null) { Console.WriteLine(" Studente non trovato."); return; }

                Console.WriteLine($"\nModifica Studente ID {studente.Id} ({studente.Nome} {studente.Cognome})");
                Console.Write($"Nuovo Nome (attuale: {studente.Nome}): ");
                studente.Nome = Console.ReadLine();
                Console.Write($"Nuovo Cognome (attuale: {studente.Cognome}): ");
                studente.Cognome = Console.ReadLine();
                Console.Write($"Nuova Età (attuale: {studente.Eta}): ");
                if (int.TryParse(Console.ReadLine(), out int nuovaEta))
                {
                    studente.Eta = nuovaEta;
                }
                else
                {
                    Console.WriteLine(" Età non valida. Mantenendo l'età precedente.");
                }

                controller.Update(studente);
                Console.WriteLine(" Studente aggiornato.");
            }
        }

        
        public static void Delete(StudenteController controller)
        {
            Console.Write("Inserisci ID Studente da eliminare: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var studente = controller.GetId(id);
                if (studente == null) { Console.WriteLine(" Studente non trovato."); return; }

                controller.Delete(id);
                Console.WriteLine($" Studente ID {id} eliminato con successo.");
            }
        }
    }
}
