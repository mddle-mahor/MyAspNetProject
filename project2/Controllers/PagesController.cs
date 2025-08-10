using Microsoft.AspNetCore.Mvc;
using project2.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project2.Controllers
{
    public class PagesController : Controller
    {
        private ICategoryService _category;
        private ITopicsService _topics;
        public PagesController(ICategoryService category, ITopicsService topics)
        {
            _category = category;
            _topics = topics;
        }

        public IActionResult Index(int id)
        {
            var t = _topics.showByCategoryId(id);
            return View(t);
        }

    }
}
