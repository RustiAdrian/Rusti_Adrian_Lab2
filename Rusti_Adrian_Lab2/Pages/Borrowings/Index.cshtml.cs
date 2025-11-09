using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusti_Adrian_Lab2.Data;
using Rusti_Adrian_Lab2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rusti_Adrian_Lab2.Pages.Borrowings
{
    public class IndexModel : PageModel
    {
        private readonly Rusti_Adrian_Lab2Context _context;

        public IndexModel(Rusti_Adrian_Lab2Context context)
        {
            _context = context;
        }

        public IList<Borrowing> Borrowing { get; set; }

        public async Task OnGetAsync()
        {
            Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                    .ThenInclude(book => book.Author)
                .Include(b => b.Member)
                .ToListAsync();
        }
    }
}