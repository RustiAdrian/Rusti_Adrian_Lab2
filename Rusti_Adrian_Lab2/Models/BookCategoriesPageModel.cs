using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusti_Adrian_Lab2.Data;
using Rusti_Adrian_Lab2.Models;

namespace Rusti_Adrian_Lab2.Models
{
    public class BookCategoriesPageModel : PageModel
    {
        public List<AssignedCategoryData>? AssignedCategoryDataList { get; set; }

        public void PopulateAssignedCategoryData(Rusti_Adrian_Lab2Context context, Book book)
        {
            var allCategories = context.Category;
            var bookCategories = new HashSet<int>();

            if (book.BookCategories != null)
            {
                bookCategories = new HashSet<int>(book.BookCategories.Select(c => c.CategoryID));
            }

            AssignedCategoryDataList = new List<AssignedCategoryData>();

            foreach (var cat in allCategories)
            {
                AssignedCategoryDataList.Add(new AssignedCategoryData
                {
                    CategoryID = cat.ID,
                    Name = cat.CategoryName ?? "",
                    Assigned = bookCategories.Contains(cat.ID)
                });
            }
        }

        public void UpdateBookCategories(Rusti_Adrian_Lab2Context context, string[]? selectedCategories, Book bookToUpdate)
        {
            if (selectedCategories == null)
            {
                bookToUpdate.BookCategories = new List<BookCategory>();
                return;
            }

            var selectedCategoriesHS = new HashSet<string>(selectedCategories);
            var bookCategories = new HashSet<int>();

            if (bookToUpdate.BookCategories != null)
            {
                bookCategories = new HashSet<int>(bookToUpdate.BookCategories.Select(c => c.CategoryID));
            }
            else
            {
                bookToUpdate.BookCategories = new List<BookCategory>();
            }

            foreach (var cat in context.Category)
            {
                if (selectedCategoriesHS.Contains(cat.ID.ToString()))
                {
                    if (!bookCategories.Contains(cat.ID))
                    {
                        bookToUpdate.BookCategories.Add(new BookCategory
                        {
                            BookID = bookToUpdate.ID,
                            CategoryID = cat.ID
                        });
                    }
                }
                else
                {
                    if (bookCategories.Contains(cat.ID))
                    {
                        BookCategory? bookToRemove = bookToUpdate.BookCategories
                            .FirstOrDefault(i => i.CategoryID == cat.ID);
                        if (bookToRemove != null)
                        {
                            context.Remove(bookToRemove);
                        }
                    }
                }
            }
        }
    }
}