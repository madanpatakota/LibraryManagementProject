using LibraryManagementProject.Data;
using LibraryManagementProject.models;
using LibraryManagementProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementProject
{
    public class PublisherRepository
    {
        public static void Main()
        {

            LibraryManagerDbContext dbcontext = new LibraryManagerDbContext();


            var publisherRecords =  dbcontext.publishers.ToList();
            // some record id which is pubisher is which is 2 

            var secondIDREcord =  publisherRecords.Find(x => x.PublisherID == 2);


            //where emplcaiton = "UK" 
            var UKPUblishsers = publisherRecords.Where(x => x.Country == "UK");


            //select id , name from employees
            var selectedREcords = publisherRecords.Select(x => new { pulihserBOOKs = x.Books, rname = x.Name });


            //publisherRecords.FirstOrDefault();



            foreach (Publisher publisher in publisherRecords)
            {
                Console.WriteLine(
                    $"{publisher.PublisherID} " +
                    $"{publisher.Name} " +
                    $"{publisher.Country}");
            }

            var authorsList = dbcontext.authors.ToList();

            var booksList = dbcontext.books.ToList();

            var catetoryList = dbcontext.categories.ToList();

            var membersList = dbcontext.members.ToList();

            var firstPublisher = dbcontext.publishers.Find(1);  // i looking the primarykey - PulihherID  
            firstPublisher?.Country = "INDIA";
            dbcontext.publishers.Update(firstPublisher);


            var secondPublisher = dbcontext.publishers.Find(2);  // i looking the primarykey - PulihherID  
            dbcontext.publishers.Remove(secondPublisher);


            dbcontext.SaveChanges();

            Console.WriteLine("Done");
        }
    }
}
