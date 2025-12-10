using ConsoleApp8.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Repositories
{
    public interface ICorsoRepository : IBaseRepository<Corso>
    {
        void EnrollStudent(int corsoId, int studenteId);
    }
}
