using ConsoleApp8.Data;
using ConsoleApp8.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Repositories
{
    public class StudenteRepository : BaseRepository<Studente>, IStudenteRepository
    {
        public StudenteRepository(ScuolaDbContext db) : base(db) { }

        
        public new List<Studente> GetAll()
        {
            return _db.Studenti
                       .Include(s => s.IscrizioniCorsi)
                       .ThenInclude(ic => ic.Corso)
                       .ToList();
        }

        
        public new Studente GetId(int id)
        {
            return _db.Studenti
                       .Include(s => s.IscrizioniCorsi)
                       .ThenInclude(ic => ic.Corso)
                       .FirstOrDefault(s => s.Id == id);
        }
    }
}
