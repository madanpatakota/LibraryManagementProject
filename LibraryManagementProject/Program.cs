//Console.WriteLine("Hello, World!");

using LibraryManagementProject.Data;
using LibraryManagementProject.models;
using LibraryManagementProject.Models;



class MainClass
{
    public static void Main()
    {
        //Category category1 = new Category()
        //{
        //    //CategoryId = 1,
        //    Name = "Poetry"
        //};
        //Author author1 = new Author()
        //{
        //    //AuthorId = 101,
        //    Name = "Rabindranath Tagore",
        //    Country = "India",
        //};
        //Book book1 = new Book()
        //{
        //    //BookId = 1,
        //    Title = "Gitanjali",
        //    Price = 100,
        //    author = author1,
        //    category = category1
        //};
        //Member member1 = new Member()
        //{
        //    //MemberId = 1,
        //    Name = "Ravi",
        //    Email = "ravi@example.com",
        //    MobileNumber = "9000000001",
        //    JoiningDate = DateTime.Now,
        //    IsActive = true
        //};


        LibraryManagerDbContext dbcontext = new LibraryManagerDbContext();



        //Single record
        //Publisher publisher1 = new Publisher()
        //{
        //    Name = "Pearson",
        //    Country = "UK"
        //};

        //muliple records
        
        List<Publisher> publishers = new List<Publisher>()
            {
                new Publisher()
                {
                    Name = "McGraw Hill",
                    Country = "USA"
                },

                new Publisher()
                {
                    Name = "Oxford University Press",
                    Country = "UK"
                }
            };



        // Add the entity to the Change Tracker.
        dbcontext.publishers.AddRange(publishers);

        //insert data..
        dbcontext.SaveChanges();

    }
}


