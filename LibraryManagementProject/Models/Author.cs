using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementProject.models
{
    public class Author
    {
        public int AuthorId { get; set; }         //1

        public string Name { get; set; }         //rabindra


        public string Country { get; set; }      //INdia


        public List<Book> Books { get; set;  }   //Many Books

        //i am not telling BookNames   Books


    }
}
