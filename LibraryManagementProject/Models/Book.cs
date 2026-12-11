using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementProject.models
{
    public class Book
    {

        //Technology , math , sceninec , his , jou
        public int BookId { get; set; }                   //1

        public string Title { get; set; }                 //Gitanjali


        public decimal Price { get; set; }                //100


        public int AuthorId { get; set; }                 //RIB001


        public int CategoryID { get; set; }               //3(novel)


        public Author author { get; set; }              // rabindratagor details


        public Category category { get; set; }         //   category details






    }
}
