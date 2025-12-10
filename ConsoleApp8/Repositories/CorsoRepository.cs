using ConsoleApp8.Data;
using ConsoleApp8.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Repositories
{
    public class CorsoRepository : BaseRepository<Corso>, ICorsoRepository
    {
        public CorsoRepository(ScuolaDbContext db) : base(db) { }

        
        public new List<Corso> GetAll()
        {
            return _db.Corsi
                      .Include(c => c.Professore)
                      .Include(c => c.IscrizioniCorsi)
                      .ThenInclude(ic => ic.Studente)
                      .ToList();
        }

        
        public new Corso GetId(int id)
        {
            return _db.Corsi
                       .Include(c => c.Professore)
                       .Include(c => c.IscrizioniCorsi)
                       .ThenInclude(ic => ic.Studente)
                       .FirstOrDefault(c => c.Id == id);
        }

        
        public void EnrollStudent(int corsoId, int studenteId)
        {
            bool alreadyEnrolled = _db.IscrizioniCorsi
                                    .Any(ic => ic.CorsoId == corsoId && ic.StudenteId == studenteId);

            if (!alreadyEnrolled)
            {
                var iscrizione = new IscrizioneCorso
                {
                    StudenteId = studenteId,
                    CorsoId = corsoId,
                    DataIscrizione = DateTime.Now
                };
                _db.IscrizioniCorsi.Add(iscrizione);
                _db.SaveChanges();
            }
            else
            {
                throw new InvalidOperationException("Studente già iscritto a questo corso.");
            }
        }
    }
}
