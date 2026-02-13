using Bookmanagment.models.book;

/// <summary>
/// manages books and services
/// </summary>
/// <author>marshal/author>
public class Bookmanagmentservice
{
    Dictionary<string, Book> bookcollection = new Dictionary<string, Book>
    {
        {"1",new Book("1","harry potter and the chamber of secrets", "J.K. rowling,","childrens fiction")},
        {"2",new Book("2","the hobbit","J.R.R tolken", "fantasy fiction")}
    };
    /// <summary>
    /// prompts user and gives options
    /// </summary>
    public void OnStart ()
    {
    Console.WriteLine ("welcome to the book magamnet system. you curremtly have 2 books in your system. what would you like to do \n 1. display books \n 2. display book by book id \n 3. add new book \n 4. remove book by book id \n 5. exit.");
    
    string userresponse = Console.ReadLine();
    
    switch(userresponse)
        {
            case "3": 
             addbook();

            break;
        }
    }
    /// <summary>
    /// method to add book to the collection
    /// </summary>
    public void addbook()
    {
        Console.WriteLine ($"please enter the book title");
        string booktitle = Console.ReadLine();
        Console.WriteLine($"please enter the book's author");
        string bookauthor = Console.ReadLine();
        Console.WriteLine($"please enter the book's genre");
        string bookgenre = Console.ReadLine();
        Console.WriteLine($"please enter the book's id");
        string bookid = Console.ReadLine();

        Book book = new Book (bookid, booktitle, bookauthor, bookgenre);
        bookcollection.Add(bookid, book);
    }
}
