using ConsoleApp8.Models;
using ConsoleApp8.Repositories;
using System.Collections.Generic;

namespace ConsoleApp8.Controllers
{
    public class StudenteController
    {
        private readonly IStudenteRepository _repository;

        public StudenteController(IStudenteRepository repository)
        {
            _repository = repository;
        }

        public void Add(Studente studente)
        {

            _repository.Add(studente);
            Console.WriteLine($"[Controller] Studente {studente.Nome} aggiunto.");
        }

        public List<Studente> GetAll() => _repository.GetAll();

        public Studente GetId(int id) => _repository.GetId(id);

        public void Update(Studente studente)
        {

            _repository.Update(studente);
            Console.WriteLine($"[Controller] Studente ID {studente.Id} modificato.");
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
            Console.WriteLine($"[Controller] Studente ID {id} eliminato.");
        }
    }
}