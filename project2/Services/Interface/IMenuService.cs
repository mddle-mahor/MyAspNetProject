using project2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project2.Services.Interface
{
    public interface IMenuService
    {
        public int AddMenu(Menu menu);

        public bool DeleteMenu(Menu menu);

        public bool UpdateMenu(Menu menu);

        public Menu FindMenuById(int id);

        public List<Menu> ShowAllMenu();

    }
}
