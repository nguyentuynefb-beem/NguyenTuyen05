using Microsoft.AspNetCore.Mvc;
using NguyenTuyen05.Models;

namespace NguyenTuyen05.Controllers
{
    public class CategoryController : Controller
    {
        private static List<Category> categories = new List<Category>
        {
            new Category { CategoryId = 1, CategoryName = "Dien thoai" },
            new Category { CategoryId = 2, CategoryName = "May tinh" },
            new Category { CategoryId = 3, CategoryName = "Laptop" },
            new Category { CategoryId = 4, CategoryName = "Den pin" },
        };

        public IActionResult Index()
        {
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                if (category.CategoryId == 0)
                {
                    category.CategoryId = categories.Count > 0
                        ? categories.Max(c => c.CategoryId) + 1
                        : 1;
                }

                categories.Add(category);
                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        public IActionResult Edit(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category updatedCategory)
        {
            var category = categories.FirstOrDefault(c => c.CategoryId == updatedCategory.CategoryId);
            if (category == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                category.CategoryName = updatedCategory.CategoryName;
                return RedirectToAction(nameof(Index));
            }

            return View(updatedCategory);
        }

        public IActionResult Details(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        public IActionResult Delete(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            categories.Remove(category);
            return RedirectToAction(nameof(Index));
        }
    }
}

