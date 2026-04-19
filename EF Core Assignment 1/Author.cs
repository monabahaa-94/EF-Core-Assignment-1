using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_1
{
    public class Author
    {
        public int Id { get; set; }
        public string FNames { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }
        public string Biography { get; set; }
        public DateTime DOB { get; set; }
        public List<Book> Books { get; set; } = new();
    }
}
