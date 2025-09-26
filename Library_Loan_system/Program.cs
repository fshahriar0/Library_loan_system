using System;
using System.Collections.Generic;
using System.Linq;

public interface IBookRepository
{
    Book? FindByIsbn(string isbn);
    void SetBookAvailable(string isbn, bool available);
    List<Book> GetAllBooks();
}

public interface ILoanRepository
{
    Loan? FindActiveLoanByBookIsbn(string isbn);
    void AddLoan(Loan loan);
    void RemoveLoan(Loan loan);
    List<Loan> GetActiveLoansForCustomer(string customerId);
}

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> books = new();

    public InMemoryBookRepository()
    {
    
        books.Add(new Book("The Great Gatsby", "F. Scott Fitzgerald", "978-0-7432-7356-5"));
        books.Add(new Book("1984", "George Orwell", "978-0-452-28423-4"));
        books.Add(new Book("To Kill a Mockingbird", "Harper Lee", "978-0-06-112008-4"));
    }

    public Book? FindByIsbn(string isbn)
    {
        return books.FirstOrDefault(b => b.Isbn == isbn);
    }

    public void SetBookAvailable(string isbn, bool available)
    {
        var book = FindByIsbn(isbn);
        if (book != null)
        {
            book.Available = available;
        }
    }

    public List<Book> GetAllBooks()
    {
        return new List<Book>(books);
    }
}

public class InMemoryLoanRepository : ILoanRepository
{
    private readonly List<Loan> loans = new();

    public Loan? FindActiveLoanByBookIsbn(string isbn)
    {
        return loans.FirstOrDefault(loan => loan.Book.Isbn == isbn && !loan.Returned);
    }

    public void AddLoan(Loan loan)
    {
        loans.Add(loan);
    }

    public void RemoveLoan(Loan loan)
    {
        loans.Remove(loan);
    }

    public List<Loan> GetActiveLoansForCustomer(string customerId)
    {
        return loans.Where(loan => loan.Customer.Id == customerId && !loan.Returned).ToList();
    }
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Isbn { get; }
    public bool Available { get; set; } = true;

    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        Isbn = isbn;
    }
}

public class Customer
{
    public string Id { get; }
    public string Name { get; }

    public Customer(string id, string name)
    {
        Id = id;
        Name = name;
    }
}
public class Loan
{
    public Book Book { get; }
    public Customer Customer { get; }
    public DateTime BorrowDate { get; }
    public DateTime DueDate { get; }
    public bool Returned { get; set; } = false;

    public Loan(Book book, Customer customer, DateTime borrowDate, DateTime dueDate)
    {
        Book = book;
        Customer = customer;
        BorrowDate = borrowDate;
        DueDate = dueDate;
    }
}

public class LoanService
{
    private readonly IBookRepository bookRepository;
    private readonly ILoanRepository loanRepository;

    public LoanService(IBookRepository bookRepository, ILoanRepository loanRepository)
    {
        this.bookRepository = bookRepository;
        this.loanRepository = loanRepository;
    }

    public bool BorrowBook(Customer customer, string isbn)
    {
        var book = bookRepository.FindByIsbn(isbn);
        if (book == null || !book.Available)
        {
            Console.WriteLine("Book not available or does not exist.");
            return false;
        }

        if (loanRepository.FindActiveLoanByBookIsbn(isbn) != null)
        {
            Console.WriteLine("Book is already borrowed by someone else.");
            return false;
        }

        var borrowDate = DateTime.Now;
        var dueDate = borrowDate.AddDays(14);
        var loan = new Loan(book, customer, borrowDate, dueDate);

        bookRepository.SetBookAvailable(isbn, false);
        loanRepository.AddLoan(loan);

        Console.WriteLine($"Book borrowed successfully. Due date: {dueDate:yyyy-MM-dd}");
        return true;
    }

    public bool ReturnBook(Customer customer, string isbn)
    {
        var activeLoan = loanRepository.FindActiveLoanByBookIsbn(isbn);
        if (activeLoan == null || activeLoan.Customer.Id != customer.Id)
        {
            Console.WriteLine("No active loan found for this book and customer.");
            return false;
        }

        activeLoan.Returned = true;
        loanRepository.RemoveLoan(activeLoan);
        bookRepository.SetBookAvailable(isbn, true);

        Console.WriteLine("Book returned successfully.");
        return true;
    }

    public List<Loan> GetActiveLoans(Customer customer)
    {
        return loanRepository.GetActiveLoansForCustomer(customer.Id);
    }
}

public class LibraryLoanSystem
{
    public static void Main(string[] args)
    {
        var bookRepo = new InMemoryBookRepository();
        var loanRepo = new InMemoryLoanRepository();
        var service = new LoanService(bookRepo, loanRepo);

        var customer = new Customer("C001", "Farhan");
        service.BorrowBook(customer, "978-0-7432-7356-5");
        service.BorrowBook(customer, "978-0-7432-7356-5");
        service.ReturnBook(customer, "978-0-7432-7356-5");
        Console.WriteLine($"Active loans: {service.GetActiveLoans(customer).Count}");
    }
}
