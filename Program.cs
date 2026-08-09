using System.Net;
using System.Reflection;
using static System.Collections.Specialized.BitVector32;

namespace Task5
{
    internal class Program
    {
        class Books
        {
            public int BookId { get; set; }
            public string NameBook { get; set; }
            public string Author { get; set; }


            public bool isAvailable { get; set; } = true;


            public Books(int BookId, string NameBook, string Author)
            {

                this.BookId = BookId;
                this.NameBook = NameBook;
                this.Author = Author;
                this.isAvailable = true;





            }

            public void printDetails()
            {
                Console.WriteLine("------------------------------------");
                Console.WriteLine($"Id [{BookId}]");
                Console.WriteLine($"[{NameBook}]");
                Console.WriteLine($"[{Author}]");
                Console.WriteLine("------------------------------------");

            }








        }

        class Member
        {
            public int MemberId { get; set; }
            public string MemberName { get; set; } = string.Empty;


          public  List<Books> BorrowedBooks = new List<Books>();

            public Member(int MemberId, string MemberName)
            {

                this.MemberId = MemberId;

                this.MemberName = MemberName;







            }






            public string printinfo()
            {
                return $"Info if this Member: [{MemberId}],[{MemberName}], ";


            }



        }
        class Librarian
        {
            public Librarian(int librarianId, string name, string department)
            {
                this.librarianId = librarianId;
                Name = name;
                Department = department;
            }

            public int librarianId { get;  set; }
            public string Name { get; set; } = string.Empty;
            public string Department { get; set; } = string.Empty;

           public string printinfo()
            {

                return $"The Id: {librarianId}, The name :{Name},the Department:{Department}";

            }






        }
        class Library
        {

            public List<Books> book = new List<Books>();
           public List<Member> MembersInfo = new List<Member>();
            public List<Librarian> LibrariansInfo = new List<Librarian>();





            public bool AddBook(int BookId, string NameBook, string Author)
            {

                foreach (var item in book)
                {
                    if (item.BookId == BookId)
                    {

                        return false;


                    }
                }
                book.Add(new Books(BookId, NameBook, Author));
                return true;







            }


            public void printallbooks()
            {
                foreach (var item in book)
                {

                    item.printDetails();

                }


            }


            public bool SearchBookid(int BookId)
            {

                foreach (var item in book)
                {
                    if (item.BookId == BookId)
                    {

                        Console.WriteLine($"Book:{item.BookId}");
                        Console.WriteLine($"Book:{item.NameBook}");
                        Console.WriteLine($"Auther: {item.Author}");

                        return true;
                    }

                }

                return false;



            }

            public bool UpdateBookInfo(int BookId, int NewBookId, string NewName, string NewAuthor)
            {

                foreach (var item in book)
                {


                    if (item.BookId == BookId)
                    {
                        {
                            item.BookId = NewBookId;

                            item.NameBook = NewName;

                            item.Author = NewAuthor;

                            return true;

                        }
                    }




                }

                return false;




            }

            public bool RemoveBook(int BookId)
            {
                {

                    foreach (var item in book)
                    {
                        if (item.BookId == BookId)
                        {

                            book.Remove(item);

                            return true;

                        }



                    }

                    return true;

                }




            }
            public bool AddMember(int MemberId, string MemberName)
            {

                foreach (var item in MembersInfo)
                {
                    if (item.MemberId == MemberId) { return false; }









                }
                MembersInfo.Add(new Member(MemberId, MemberName))


                    ; return true;
            }

            public bool AddLibrarian(int LibrarianId, string Name, string Department)
            {

                foreach (var item in LibrariansInfo)
                {
                    if (item.librarianId == LibrarianId)
                    {
                        return false;
                    }


                }
                LibrariansInfo.Add(new Librarian(LibrarianId, Name, Department));
                return true;

            }
            public bool BorrowBook(int BookId, int MemberId)
            {
                Books foundBook = null;
                Member foundMember = null;

                foreach (var book in book)
                {
                    if (book.BookId == BookId)
                    {
                        foundBook = book;
                        break;
                    }
                }

                foreach (var member in MembersInfo)
                {
                    if (member.MemberId == MemberId)
                    {
                        foundMember = member;
                        break;
                    }
                }

                if (foundBook == null || foundMember == null)
                    return false;

                if (!foundBook.isAvailable)
                    return false;

                foundMember.BorrowedBooks.Add(foundBook);
                foundBook.isAvailable = false;

                return true;
            }
            public bool HasBorrowedBook(int MemberId, int BookId)
            {
                foreach (var member in MembersInfo)
                {
                    if (member.MemberId == MemberId)
                    {
                        foreach (var book in member.BorrowedBooks)
                        {
                            if (book.BookId == BookId)
                            {
                                return true;
                            }
                        }
                    }
                }

                return false;
            }
            public int AvailableBooks()
            {
                int count = 0;

                foreach (var item in book)
                {
                    if (item.isAvailable)
                    {
                        count++;
                    }
                }

                return count;
            }





        }




            static void Main(string[] args)
            {


                Library library = new Library();

                int selction;

                do
                {

                    Console.WriteLine("\n1.Add a new book");
                    Console.WriteLine("2.View all Books:");
                    Console.WriteLine("3.Search for a Book by ID");
                    Console.WriteLine("4.Update Book info");
                    Console.WriteLine("5.delet a book");
                    Console.WriteLine("6.Add a new Member");
                    Console.WriteLine("7.Add a new Librarian");
                    Console.WriteLine("8.Borrow a Book");
                    Console.WriteLine("9.View all Member");
                    Console.WriteLine("10.View all Librarians");
                    Console.WriteLine("11.Check if Member borrowed a Book");
                    Console.WriteLine("12.Show number of Available Books");
                    Console.WriteLine("0.EXIT");
                    Console.WriteLine("put your selction");

                    selction = Convert.ToInt32(Console.ReadLine());

                    switch (selction)
                    {

                        case 1:
                            Console.WriteLine("Put the Id of the Book: ");
                            int BookId = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Put the Name of the Book: ");
                            string NameBook = Console.ReadLine();
                            Console.WriteLine("The name of Author: ");
                            string Author = Console.ReadLine();


                            Books bookinfo1 = new Books(BookId, NameBook, Author);

                            bookinfo1.printDetails();
                            bool bookinfo = library.AddBook(BookId, NameBook, Author);
                            Console.WriteLine("The new info added");
                            break;

                        case 2:

                            library.printallbooks();



                            break;


                        case 3:

                            Console.WriteLine("Put the Id num: ");
                            BookId = Convert.ToInt32(Console.ReadLine());
                            library.SearchBookid(BookId);




                            break;

                        case 4:
                            Console.WriteLine("\nPut The Id that you want to change: ");
                            BookId = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("put the new Id: ");
                            int NewBookId = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Put the new name of the book: ");
                            string NewName = Console.ReadLine();
                            Console.WriteLine("Put the new Name if Author: ");
                            string NewAuthor = Console.ReadLine();
                            library.UpdateBookInfo(BookId, NewBookId, NewName, NewAuthor);
                            library.printallbooks();



                            break;


                        case 5:
                            Console.WriteLine("\n Put the ID of the book that you want to Remov: ");
                            BookId = Convert.ToInt32(Console.ReadLine());
                            library.RemoveBook(BookId);
                            Console.WriteLine("Removed");



                            break;


                        case 6:
                            Console.WriteLine("Put the Id of the member: ");
                            int MemberId = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Put the name: ");
                            string MemberName = Console.ReadLine();
                            library.AddMember(MemberId, MemberName);
                            foreach (var item in library.MembersInfo)
                            {

                                Console.WriteLine(item.printinfo());

                            }
                            Console.WriteLine("The new member Added");
                            break;


                        case 7:
                            Console.WriteLine("Put the id if the Librarian: ");
                            int LibrarianId= Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Put the name: ");
                            string Name = Console.ReadLine();
                            Console.WriteLine("Put the Department ");
                            string Department = Console.ReadLine();

                            library.AddLibrarian(LibrarianId, Name, Department);
                            foreach(var item in library.LibrariansInfo)
                            {
                                Console.WriteLine(item.printinfo());



                            }
                            Console.WriteLine("Added");

                            break;

                    case 8:
                        Console.WriteLine("Put the ID of the Book: ");
                        int BorrowBookId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Put the ID of the Member: ");
                        int BorrowMemberId = Convert.ToInt32(Console.ReadLine());

                        bool borrowed = library.BorrowBook(BorrowBookId, BorrowMemberId);

                        if (borrowed)
                        {
                            Console.WriteLine("Book borrowed successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Cannot borrow this book.");
                        }



                        break;

                    case 9:
                        foreach (var item in library.MembersInfo)
                        {
                            Console.WriteLine(item.printinfo());
                        }



                        break;
                    
                    case 10:
                        foreach (var item in library.LibrariansInfo)
                        {
                            Console.WriteLine(item.printinfo());
                        }
                        break;

                    case 11:
                        Console.WriteLine("Put Member ID:");
                        int CheckMemberId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Put Book ID:");
                        int CheckBookId = Convert.ToInt32(Console.ReadLine());

                        if (library.HasBorrowedBook(CheckMemberId, CheckBookId))
                        {
                            Console.WriteLine("Yes, this member has borrowed this book.");
                        }
                        else
                        {
                            Console.WriteLine("No, this member has not borrowed this book.");
                        }

                        break;

                    case 12:
                        int availableBooks = library.AvailableBooks();

                        Console.WriteLine($"Available Books: {availableBooks}");

                        break;



                    case 0:
                        Console.WriteLine("Goodbye!");
                        return;








                }























                } while (true);










            }
        }
    }
  