using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICategoryService
{
    List<Category> GetAll();
    Category? GetById(int id);
    void AddCategory(Category category);
    void UpdateCategory(Category category);
    void DeleteCategory(int id);
}
