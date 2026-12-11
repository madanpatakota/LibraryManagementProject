using LibraryManagementProject.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementProject.Models
{
    public class Publisher
    {
        public int PublisherID { get; set;  }
        public string Name { get; set; }

        public string Country { get; set; }

        public List<Book> Books { get; set; }
    }
}
