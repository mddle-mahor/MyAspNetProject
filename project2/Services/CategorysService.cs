using project2.Models;
using project2.Models.Context;
using project2.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace project2.Services
{
    public class CategoryService : ICategoryService
    {
        private MahoorContext _context;
        public CategoryService(MahoorContext context)
        {
            _context = context;
        }
        public int AddCategory(Category category)
        {

            _context.Add(category);
            _context.SaveChanges();
            return category.CategoryId;
        }

        public bool DeleteCategory(Category category)
        {
            try
            {
                _context.categorys.Remove(category);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }

        public Category FindCategoryById(int categoryId)
        {
                return _context.categorys.Find(categoryId);
        }

        public List<Category> ShowAllCategory()
        {
            return _context.categorys.ToList();
        }

        public bool UpdateCategory(Category category)
        {
            _context.categorys.Update(category);
            _context.SaveChanges();
            return true;
        }
    }

}
