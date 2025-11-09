using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusti_Adrian_Lab2.Data;
using Rusti_Adrian_Lab2.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Rusti_Adrian_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Rusti_Adrian_Lab2Context _context;

        public IndexModel(Rusti_Adrian_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;

        public string TitleSort { get; set; } = "";
        public string AuthorSort { get; set; } = "";
        public string CurrentFilter { get; set; } = "";

        public async Task OnGetAsync(string sortOrder, string searchString)
        {
            TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "Author" ? "author_desc" : "Author";
            CurrentFilter = searchString;

            IQueryable<Book> booksIQ = from b in _context.Book
                                       select b;

            if (!string.IsNullOrEmpty(searchString))
            {
                booksIQ = booksIQ.Where(s => s.Title.Contains(searchString)
                                           || s.Author.FirstName.Contains(searchString)
                                           || s.Author.LastName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "title_desc":
                    booksIQ = booksIQ.OrderByDescending(s => s.Title);
                    break;
                case "Author":
                    booksIQ = booksIQ.OrderBy(s => s.Author.LastName);
                    break;
                case "author_desc":
                    booksIQ = booksIQ.OrderByDescending(s => s.Author.LastName);
                    break;
                default:
                    booksIQ = booksIQ.OrderBy(s => s.Title);
                    break;
            }

            Book = await booksIQ
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}