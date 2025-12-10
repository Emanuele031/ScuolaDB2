using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Models
{
    public class Studente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Matricola { get; set; }

        public int Eta { get; set; }
        public ICollection<IscrizioneCorso> IscrizioniCorsi { get; set; } = new List<IscrizioneCorso>();
    }
}
