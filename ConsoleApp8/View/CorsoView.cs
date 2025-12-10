using ConsoleApp8.Controllers;
using ConsoleApp8.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.View
{
    public static class CorsoView
    {
        
        public static void Show(CorsoController corsoController, ProfessoreController profController, StudenteController studController)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- GESTIONE CORSI ---");
                Console.WriteLine("1. Aggiungi");
                Console.WriteLine("2. Visualizza Tutto");
                Console.WriteLine("3. Recupera per ID");
                Console.WriteLine("4. Modifica");
                Console.WriteLine("5. Elimina");
                Console.WriteLine("6. Iscrivi Studente");
                Console.WriteLine("7. Torna al Menu Principale");
                Console.Write("\nSelezione: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1: Add(corsoController, profController); break;
                        case 2: GetAll(corsoController); break;
                        case 3: GetId(corsoController); break;
                        case 4: Update(corsoController, profController); break;
                        case 5: Delete(corsoController); break;
                        case 6: EnrollStudent(corsoController, studController); break;
                        case 7: return;
                        default: Console.WriteLine("Selezione non valida."); break;
                    }
                }
                else { Console.WriteLine("Input non valido."); }

                Console.WriteLine("\nPremi un tasto per continuare...");
                Console.ReadKey();
            }
        }

        
        public static void Add(CorsoController controller, ProfessoreController profController)
        {
            var professori = profController.GetAll();
            if (!professori.Any())
            {
                Console.WriteLine(" ATTENZIONE: Nessun Professore registrato. Impossibile creare un Corso.");
                return;
            }

            Console.Write("Nome Corso: "); string nome = Console.ReadLine();
            Console.Write("Crediti: ");
            if (!int.TryParse(Console.ReadLine(), out int crediti)) { Console.WriteLine("Crediti non validi."); return; }

            Console.WriteLine("\nProfessori disponibili:");
            professori.ForEach(p => Console.WriteLine($"ID: {p.Id}, Nome: {p.Nome}"));
            Console.Write("ID Professore Insegnante: ");

            if (int.TryParse(Console.ReadLine(), out int profId))
            {
                var nuovoCorso = new Corso { Nome = nome, Crediti = crediti, ProfessoreId = profId };
                controller.Add(nuovoCorso);
                Console.WriteLine(" Corso aggiunto (se Professore ID valido).");
            }
            else { Console.WriteLine("ID Professore non valido."); }
        }

        
        public static void GetAll(CorsoController controller)
        {
            var corsi = controller.GetAll();
            if (!corsi.Any()) { Console.WriteLine("Nessun corso presente."); return; }

            Console.WriteLine("\n--- ELENCO CORSI ---");
            foreach (var c in corsi)
            {
                string profNome = c.Professore != null
                    ? $"{c.Professore.Nome} {c.Professore.Cognome}"
                    : "N.D. (Professore rimosso)";
                Console.WriteLine($"\n=======================================");
                Console.WriteLine($"ID: {c.Id} | Nome Corso: {c.Nome} | Crediti: {c.Crediti}");
                Console.WriteLine($"PROFESSORE: {profNome}");
                if (c.IscrizioniCorsi != null && c.IscrizioniCorsi.Any())
                {
                    Console.WriteLine("STUDENTI ISCRITTI:");
                   
                    var studentiNomi = c.IscrizioniCorsi
                                        .Select(ic => $"{ic.Studente.Nome} {ic.Studente.Cognome}")
                                        .ToList();

                    Console.WriteLine($"  -> {string.Join(", ", studentiNomi)}");
                }
                else
                {
                    Console.WriteLine("STUDENTI ISCRITTI: Nessuno");
                }
            }
        }

        
        public static void GetId(CorsoController controller)
        {
            Console.Write("Inserisci ID Corso: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var corso = controller.GetId(id);
                if (corso != null)
                {
                    Console.WriteLine($"\n--- DETTAGLIO CORSO ---");
                    Console.WriteLine($"ID: {corso.Id}, Nome: {corso.Nome}, Professore: {corso.Professore?.Nome ?? "N.D."}");

                    if (corso.IscrizioniCorsi.Any())
                    {
                        Console.WriteLine("--- Studenti Iscritti ---");
                        foreach (var ic in corso.IscrizioniCorsi)
                        {
                            Console.WriteLine($"- ID Studente: {ic.Studente.Id}, Nome: {ic.Studente.Nome} (Iscr. il: {ic.DataIscrizione:dd/MM/yyyy})");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($" Corso con ID {id} non trovato.");
                }
            }
        }

        
        public static void Update(CorsoController controller, ProfessoreController profController)
        {
            Console.Write("Inserisci ID Corso da modificare: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var corso = controller.GetId(id);
                if (corso == null) { Console.WriteLine(" Corso non trovato."); return; }

                Console.WriteLine($"\nModifica Corso ID {corso.Id} ({corso.Nome})");
                Console.Write($"Nuovo Nome (attuale: {corso.Nome}): ");
                corso.Nome = Console.ReadLine();

                Console.Write($"Nuovi Crediti (attuale: {corso.Crediti}): ");
                if (int.TryParse(Console.ReadLine(), out int crediti))
                    corso.Crediti = crediti;

                Console.Write($"Nuovo ID Professore (attuale: {corso.ProfessoreId}): ");
                if (int.TryParse(Console.ReadLine(), out int profId))
                {
                   
                    if (profController.GetId(profId) != null)
                    {
                        corso.ProfessoreId = profId;
                        controller.Update(corso);
                        Console.WriteLine(" Corso aggiornato.");
                    }
                    else
                    {
                        Console.WriteLine(" ID Professore non valido. Aggiornamento annullato.");
                    }
                }
            }
        }

        
        public static void Delete(CorsoController controller)
        {
            Console.Write("Inserisci ID Corso da eliminare: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var corso = controller.GetId(id);
                if (corso == null) { Console.WriteLine(" Corso non trovato."); return; }

                controller.Delete(id);
                Console.WriteLine($" Corso ID {id} eliminato con successo.");
            }
        }

       
        public static void EnrollStudent(CorsoController corsoController, StudenteController studController)
        {
            
            if (!studController.GetAll().Any() || !corsoController.GetAll().Any())
            {
                Console.WriteLine(" Assicurati che esistano Studenti e Corsi prima di iscrivere.");
                return;
            }

            Console.Write("Inserisci ID Studente da iscrivere: ");
            if (!int.TryParse(Console.ReadLine(), out int studenteId)) { Console.WriteLine("ID Studente non valido."); return; }

            Console.Write("Inserisci ID Corso di destinazione: ");
            if (!int.TryParse(Console.ReadLine(), out int corsoId)) { Console.WriteLine("ID Corso non valido."); return; }

           
            corsoController.EnrollStudent(corsoId, studenteId);
        }
    }
}
