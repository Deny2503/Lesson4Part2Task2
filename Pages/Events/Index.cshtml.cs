using Lesson4Part2Task2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lesson4Part2Task2.Pages.Events
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public IList<Event> Events { get; set; }

        [BindProperty(SupportsGet = true)] public string SearchString { get; set; }
        [BindProperty(SupportsGet = true)] public string SortOrder { get; set; }
        [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;
        private const int PageSize = 10;

        public async Task OnGetAsync()
        {
            var query = _context.Events
                .Include(e => e.EventParticipants)
                    .ThenInclude(ep => ep.Participant)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(e => e.Title.Contains(SearchString)
                                      || e.Location.Contains(SearchString));
            }

            query = SortOrder == "count_desc"
                ? query.OrderByDescending(e => e.EventParticipants.Count)
                : query.OrderBy(e => e.EventParticipants.Count);

            Events = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
