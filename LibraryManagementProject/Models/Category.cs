using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementProject.models
{
    public class Category
    {
        public int CategoryId { get; set; }      //    1

        public string Name { get; set; }        //     Technology         

        public List<Book> Books { get; set; }   //     Angular , .net , js , ts 
    }
}
