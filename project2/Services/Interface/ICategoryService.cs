using project2.Models;
using System.Collections.Generic;

namespace project2.Services.Interface { 

    public interface ICategoryService
    {
        public int AddCategory(Category category);
        public bool DeleteCategory(Category category);
        public Category FindCategoryById(int categoryId);
        public List<Category> ShowAllCategory();
        public bool UpdateCategory(Category category);
    }
}
