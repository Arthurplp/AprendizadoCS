using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AprendizadoC.Models;

namespace AprendizadoC.ViewComponents
{
    public class SaudacoesAlunoViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var aluno = new Aluno() { Nome = "Eduardo" };

            return View(aluno);
        }
    }
}