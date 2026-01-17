using System;
using System.Collections.Generic;
using System.Linq;

namespace VirtualLibrary
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Book(int id, string title, string author)
        {
            BookId = id;
            Title = title;
            Author = author;
        }

        public override string ToString()
        {
            string status = IsAvailable ? "Dostępna" : "Wypożyczona";
            return $"[{BookId}] '{Title}' - {Author} ({status})";
        }
    }

    public class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set; }

        public Member(int id, string name)
        {
            MemberId = id;
            Name = name;
        }
    }

    public class Loan
    {
        public Book Book { get; set; }
        public Member Member { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public Loan(Book book, Member member)
        {
            Book = book;
            Member = member;
            LoanDate = DateTime.Now;
            ReturnDate = null;
        }

        public void EndLoan()
        {
            ReturnDate = DateTime.Now;
            Book.IsAvailable = true;
        }
    }

    public class Library
    {
        private List<Book> books = new List<Book>();
        private List<Member> members = new List<Member>();
        private List<Loan> loans = new List<Loan>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void RegisterMember(Member member)
        {
            members.Add(member);
        }

        public void BorrowBook(int bookId, int memberId)
        {
            var book = books.FirstOrDefault(b => b.BookId == bookId);
            var member = members.FirstOrDefault(m => m.MemberId == memberId);

            if (book != null && member != null)
            {
                if (book.IsAvailable)
                {
                    book.IsAvailable = false;
                    loans.Add(new Loan(book, member));
                    Console.WriteLine($"Sukces: {member.Name} wypożyczył '{book.Title}'.");
                }
                else
                {
                    Console.WriteLine($"Błąd: Książka '{book.Title}' jest już wypożyczona.");
                }
            }
            else
            {
                Console.WriteLine("Błąd: Nie znaleziono książki lub użytkownika.");
            }
        }

        public void ReturnBook(int bookId)
        {
            var loan = loans.FirstOrDefault(l => l.Book.BookId == bookId && l.ReturnDate == null);

            if (loan != null)
            {
                loan.EndLoan();
                Console.WriteLine($"Sukces: Zwrócono książkę '{loan.Book.Title}'.");
            }
            else
            {
                Console.WriteLine("Błąd: Ta książka nie jest obecnie wypożyczona.");
            }
        }

        public void ShowInventory()
        {
            Console.WriteLine("\n--- Stan Biblioteki ---");
            foreach (var book in books)
            {
                Console.WriteLine(book.ToString());
            }
            Console.WriteLine("-----------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Library lib = new Library();

            lib.AddBook(new Book(1, "Wiedźmin: Ostatnie Życzenie", "A. Sapkowski"));
            lib.AddBook(new Book(2, "Czysty Kod", "R. C. Martin"));
            lib.AddBook(new Book(3, "Diuna", "F. Herbert"));

            lib.RegisterMember(new Member(101, "Jan Kowalski"));
            lib.RegisterMember(new Member(102, "Anna Nowak"));

            lib.ShowInventory();

            lib.BorrowBook(1, 101);
            lib.BorrowBook(2, 102);
            lib.BorrowBook(1, 102);

            lib.ShowInventory();

            lib.ReturnBook(1);

            lib.ShowInventory();

            Console.WriteLine("Naciśnij dowolny klawisz...");
            Console.ReadKey();
        }
    }
}