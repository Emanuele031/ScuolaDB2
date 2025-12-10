using ConsoleApp8.Models;
using ConsoleApp8.Repositories;
using System.Collections.Generic;

namespace ConsoleApp8.Controllers
{
    public class CorsoController
    {
        private readonly ICorsoRepository _repository;

        public CorsoController(ICorsoRepository repository)
        {
            _repository = repository;
        }

        public void Add(Corso corso)
        {

            _repository.Add(corso);
            Console.WriteLine($"[Controller] Corso {corso.Nome} aggiunto.");
        }

        public List<Corso> GetAll() => _repository.GetAll();

        public Corso GetId(int id) => _repository.GetId(id);

        public void Update(Corso corso)
        {

            _repository.Update(corso);
            Console.WriteLine($"[Controller] Corso ID {corso.Id} modificato.");
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
            Console.WriteLine($"[Controller] Corso ID {id} eliminato.");
        }

        public void EnrollStudent(int corsoId, int studenteId)
        {
            try
            {
                _repository.EnrollStudent(corsoId, studenteId);
                Console.WriteLine($"[Controller] Iscrizione studente {studenteId} al corso {corsoId} effettuata.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"ERRORE DI ISCRIZIONE: {ex.Message}");
            }
            catch (Exception)
            {
                Console.WriteLine("ERRORE: Impossibile effettuare l'iscrizione. Verificare ID Studente e ID Corso.");
            }
        }
    }
}