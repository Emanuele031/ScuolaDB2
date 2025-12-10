using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Models
{
    public class Professore
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string CodiceFiscale { get; set; }

        
        public ICollection<Corso> CorsiInsegnati { get; set; } = new List<Corso>();
    }
}
