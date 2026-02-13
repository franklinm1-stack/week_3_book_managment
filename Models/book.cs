 namespace Bookmanagment.models.book;
/// class to hold all book related fields


    public class Book
    {
        //ID is a uniqe id
         string bookid {get; set;}
         string Title {get; set;}
         string Author {get; set;}
         int year {get; set;}
         string Genre {get; set;}

     /// <summary>
     /// for all new books
     /// </summary>
     /// <param name="id"></param>
     /// <param name="title"></param>
     /// <param name="author"></param>
     /// <param name="genre"></param>
    public Book(string id, string title, string author, string genre)
    {
        bookid = id;
        Title = title;
        Author = author;
        Genre = genre;
    }
}
