using project2.Models;
using project2.Models.Context;
using project2.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project2.Services
{
    public class MenuService : IMenuService
    {
        private MahoorContext _context;
        public MenuService(MahoorContext context)
        {
            _context = context;
        }
        public int AddMenu(Menu menu)
        {
            try
            {
                _context.menus.Add(menu);
                _context.SaveChanges();
                return menu.MenuId;
            }
            catch
            {
                return 0;
            }
        }

        public bool DeleteMenu(Menu menu)
        {
            try
            {
                _context.menus.Remove(menu);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Menu FindMenuById(int id)
        {
            return _context.menus.Find(id);
        }

        public List<Menu> ShowAllMenu()
        {
            return _context.menus.ToList();
        }

        public bool UpdateMenu(Menu menu)
        {
            try
            {
                _context.menus.Update(menu);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
