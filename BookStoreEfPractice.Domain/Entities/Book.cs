using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreEfPractice.Domain.Entities
{
    public class Book :BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int PublishYear { get; set; }
        public int Stock { get; set; }

        // Foreign Keys
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public int PublisherId { get; set; }

        // Navigation Properties
        public Author Author { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public Publisher Publisher { get; set; } = null!;
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();


    }
}
