using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AprendizadoC.Models;

namespace AprendizadoC.Controllers
{
    public class ModelsController : Controller
    {
        public IActionResult Index()
        {
            var aluno = new Aluno()
            {
                Nome = "A",
                Email = "Eduardo",
                ConfirmEmail = "eduardo.com"
            };

            if (TryValidateModel(aluno))
            {
                return View(aluno); 
            }

            var ms = ModelState;

            var erros = ModelState.Select(x => x.Value.Errors)
                .Where(y => y.Count > 0) .ToList();

            erros.ForEach(r => Console.WriteLine(r.First().ErrorMessage));

            return View(); 
        }
    }
}