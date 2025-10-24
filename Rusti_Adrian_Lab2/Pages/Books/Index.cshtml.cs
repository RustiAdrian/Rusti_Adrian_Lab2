using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusti_Adrian_Lab2.Data;
using Rusti_Adrian_Lab2.Models;

namespace Rusti_Adrian_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Rusti_Adrian_Lab2Context _context;

        public IndexModel(Rusti_Adrian_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = null!;
        public BookData BookD { get; set; } = null!;
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            BookD = new BookData();

            BookD.Books = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories!)
                .ThenInclude(bc => bc.Category)
                .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories?.Select(s => s.Category) ?? new List<Category>();
            }
        }
    }
}