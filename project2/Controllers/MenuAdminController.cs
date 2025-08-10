using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project2.Models;
using project2.Models.Context;
using project2.Services.Interface;

namespace project2.Controllers
{
    public class MenuAdminController : Controller
    {
        private readonly MahoorContext _context;
        private IMenuService _menuService;

        public MenuAdminController(MahoorContext context, IMenuService menuService)
        {
            _context = context;
            _menuService = menuService;
        }

        public IActionResult Index()
        {
            return View(_menuService.ShowAllMenu());
        }
        //// GET: MenuAdmin
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.menus.ToListAsync());
        //}

        // GET: MenuAdmin/Details/5
        public IActionResult Details(int id)
        {
           

            var menu = _menuService
                .FindMenuById(id);
            if (menu == null)
            {
                return NotFound();
            }

            return View(menu);
        }

        // GET: MenuAdmin/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MenuAdmin/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("MenuId,MenuTitle,Menudescription,MenuImage,MenuSort")] Menu ali)
        {
            if (ModelState.IsValid)
            {
                _menuService.AddMenu(ali);
                return RedirectToAction(nameof(Index));
            }
            return View(ali);
        }

        // GET: MenuAdmin/Edit/5
        public IActionResult Edit(int id)
        {
            

            var menu = _menuService.FindMenuById(id);
            if (menu == null)
            {
                return NotFound();
            }
            return View(menu);
        }

        // POST: MenuAdmin/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("MenuId,MenuTitle,Menudescription,MenuImage,MenuSort")] Menu menu)
        {
            if (id != menu.MenuId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _menuService.UpdateMenu(menu);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenuExists(menu.MenuId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(menu);
        }

        // GET: MenuAdmin/Delete/5
        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menu =  _menuService
                .FindMenuById(id);
            if (menu == null)
            {
                return NotFound();
            }

            return View(menu);
        }

        // POST: MenuAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var menu = _menuService.FindMenuById(id);
            _menuService.DeleteMenu(menu);
            return RedirectToAction(nameof(Index));
        }

        private bool MenuExists(int id)
        {
            return _context.menus.Any(e => e.MenuId == id);
        }
    }
}
