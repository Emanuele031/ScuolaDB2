using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Models
{
    public class IscrizioneCorso
    {
        
        public int StudenteId { get; set; }
        public int CorsoId { get; set; }

        public DateTime DataIscrizione { get; set; } = DateTime.Now;

        
        public Studente Studente { get; set; }
        public Corso Corso { get; set; }
    }
}
