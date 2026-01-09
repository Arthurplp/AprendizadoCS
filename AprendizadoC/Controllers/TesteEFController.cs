using AprendizadoC.Data;
using Microsoft.AspNetCore.Mvc;
using AprendizadoC.Models;

namespace AprendizadoC.Controllers
{
    public class TesteEFController : Controller
    {
        public AppDbContext Db { get; set; }

        public TesteEFController( AppDbContext db)
        {
            Db = db;
        }
        public IActionResult Index()
        {
            var aluno = new Aluno()
            {
                Nome = "Eduardo",
                Email = "Hello@Edu.com",
                DataNasc = new DateTime(1999, 04, 24),
                Avaliacao = 5,
                Ativo = true
            };

          /*  Db.Alunos.Add(aluno);
            Db.SaveChanges(); */

            var alunosChange = Db.Alunos.Where(a => a.Nome == "Eduardo Teste").FirstOrDefault();
             //alunosChange.Nome = "Eduardo Teste";

           /* Db.Alunos.Update(alunosChange);
            Db.SaveChanges(); */

            Db.Alunos.Remove(alunosChange);
            Db.SaveChanges();

            return Content("Iti");
        }
    }
}
