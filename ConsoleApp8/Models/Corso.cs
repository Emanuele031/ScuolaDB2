using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Models
{
    public class Corso
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Crediti { get; set; }

        
        public int ProfessoreId { get; set; }
        public Professore Professore { get; set; } 

        
        public ICollection<IscrizioneCorso> IscrizioniCorsi { get; set; } = new List<IscrizioneCorso>();
    }
}
