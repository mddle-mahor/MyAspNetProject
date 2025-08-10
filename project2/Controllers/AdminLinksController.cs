using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project2.Models;
using project2.Models.Context;
using project2.Services.Interface;

namespace project2.Controllers
{
    public class AdminLinksController : Controller
    {
        private readonly MahoorContext _context;
        private ILinksService _linkService;

        public AdminLinksController(MahoorContext context, ILinksService linkService)
        {
            _context = context;
            _linkService = linkService;
        }

        // GET: AdminLinks
        public IActionResult Index()
        {
            return View(_linkService.ShowAllLink());
        }

        // GET: AdminLinks/Details/5
        public IActionResult Details(int id)
        {


            var link = _linkService
                .FindLinkById(id);
            if (link == null)
            {
                return NotFound();
            }

            return View(link);
        }

        // GET: AdminLinks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AdminLinks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("LinkId,LinkTitle,LinkDescription,LinkUrl,LinkView,LinkdateTime")] Link link)
        {
            if (ModelState.IsValid)
            {
                _linkService.AddLink(link);
                return RedirectToAction(nameof(Index));
            }
            return View(link);
        }

        // GET: AdminLinks/Edit/5
        public IActionResult Edit(int id)
        {


            var link = _linkService.FindLinkById(id);
            if (link == null)
            {
                return NotFound();
            }
            return View(link);
        }

        // POST: AdminLinks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("MenuId,MenuTitle,Menudescription,MenuImage,MenuSort")] Link link)
        {
            if (id != link.LinkId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _linkService.UpdateLink(link);
                }
                catch (DbUpdateConcurrencyException)
                {
                   
                        return NotFound();
                    
                }
                return RedirectToAction(nameof(Index));
            }
            return View(link);
        }

        // GET: AdminLinks/Delete/5
        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var link = _linkService
                .FindLinkById(id);
            if (link == null)
            {
                return NotFound();
            }

            return View(link);
        }

        // POST: AdminLinks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var link = _linkService.FindLinkById(id);
            _linkService.DeleteLink(link);
            return RedirectToAction(nameof(Index));
        }

     
    }
}
