using BusinessLayer;

namespace PresentationLayer.ViewModels
{
    public class DashboardViewModel
    {
        public List<Book> LatestBooks { get; set; } = new();

        public int BooksCount { get; set; }

        public int AuthorsCount { get; set; }

        public int MembersCount { get; set; }

        public int LoansCount { get; set; }
    }
}
