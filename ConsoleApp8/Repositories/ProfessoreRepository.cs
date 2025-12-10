using ConsoleApp8.Data;
using ConsoleApp8.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Repositories
{
    public class ProfessoreRepository : BaseRepository<Professore>, IProfessoreRepository
    {
        public ProfessoreRepository(ScuolaDbContext db) : base(db) { }

        
        public new List<Professore> GetAll()
        {
            return _db.Professori.Include(p => p.CorsiInsegnati).ToList();
        }

        
        public new Professore GetId(int id)
        {
            return _db.Professori
                       .Include(p => p.CorsiInsegnati)
                       .FirstOrDefault(p => p.Id == id);
        }
    }
}
