using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp.Models;

namespace WarehouseApp.Interfaces
{
    public interface ICategoryRepository
    {
        void AddCategory(string name, int? parentId = null);
        List<Category> GetAllCategories();
        Category GetCategoryById(int id);
        void UpdateCategory(int id, string name, int? parentId);
        void DeleteCategory(int id);
    }
}