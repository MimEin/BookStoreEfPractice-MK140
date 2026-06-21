using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreEfPractice.Domain.Entities
{
    public class Publisher : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
