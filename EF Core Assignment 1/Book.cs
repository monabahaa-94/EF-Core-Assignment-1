using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_1
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ISBN { get; set; }
        public int Price { get; set; }
        public int NoOfPages { get; set; }
        public int PublishedYear { get; set; }
        public bool InStock { get; set; }

        public int CategoryId { get; set; }
        public Category category { get; set; }
        public List<Author> Authors { get; set; } = new ();

    }
}
