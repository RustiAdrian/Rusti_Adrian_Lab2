using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusti_Adrian_Lab2.Data;
using Rusti_Adrian_Lab2.Models;

namespace Rusti_Adrian_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Rusti_Adrian_Lab2Context _context;

        public DetailsModel(Rusti_Adrian_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                    .ThenInclude(book => book.Author)
                .Include(b => b.Member)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}