using ConsoleApp8.Models;
using ConsoleApp8.Repositories;
using System.Collections.Generic;

namespace ConsoleApp8.Controllers
{
    public class ProfessoreController
    {
        private readonly IProfessoreRepository _repository;

        public ProfessoreController(IProfessoreRepository repository)
        {
            _repository = repository;
        }

        public void Add(Professore professore)
        {

            _repository.Add(professore);
            Console.WriteLine($"[Controller] Professore {professore.Nome} aggiunto.");
        }

        public List<Professore> GetAll() => _repository.GetAll();

        public Professore GetId(int id) => _repository.GetId(id);

        public void Update(Professore professore)
        {

            _repository.Update(professore);
            Console.WriteLine($"[Controller] Professore ID {professore.Id} modificato.");
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
            Console.WriteLine($"[Controller] Professore ID {id} eliminato.");
        }
    }
}