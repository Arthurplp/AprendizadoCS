using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AprendizadoC.Controllers
{

    [Route("minha-conta", Order = 0)]
    [Route("gestao-da-conta", Order = 1)]
    public class TestesController : Controller
    {
        // GET: Testes1Controller
        public ActionResult Index()
        {
            return View();
        }

        // GET: Testes1Controller/Details/5
        [HttpGet("detalhes/{id:int}")]
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Testes1Controller/Create
        [HttpGet("novo")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Testes1Controller/Create
        [HttpPost("novo")]
        [ValidateAntiForgeryToken]
        public ActionResult Create([FromForm]IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Testes1Controller/Edit/5
        [HttpGet("editar/{id:int}")]
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Testes1Controller/Edit/5
        [HttpPost("editar/{id:int}")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, [FromForm] IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Testes1Controller/Delete/5
        [HttpGet("excluir/{id:int}")]
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Testes1Controller/Delete/5
        [HttpPost("excluir/{id:int}")]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
