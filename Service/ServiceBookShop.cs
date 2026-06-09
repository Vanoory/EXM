using EXAM_EF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EXAM_EF.Service
{
    public class ServiceBookShop
    {
        private readonly BookShopDbContext _context;
        public ServiceBookShop(BookShopDbContext context)
        {
            _context = context;
        }
        public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }
        public IQueryable<Book> GetAllBooks()
        {
            return _context.Books;
        }
        public void DeleteBook(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }
        public void UpdatePrice(int id, decimal newPrice)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                book.Price = newPrice;
                _context.SaveChanges();
            }
        }
        public void SellBook(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null && book.Count > 0)
            {
                book.Count--;
                _context.SaveChanges();
            }
        }
        public void WriteOffBook(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null && book.Count > 0)
            {
                book.Count--;
                _context.SaveChanges();
            }
        }
        public IQueryable<User> GetAllUsers()
        {
            return _context.Users;
        }
        public User? Login(string login, string password)
        {
            return _context.Users
                .FirstOrDefault(u =>
                    u.Login == login &&
                    u.Password == password);
        }
        public void DiscountGenre(string genre, decimal percent)
        {
            var books = _context.Books
                .Where(b => b.Genre == genre)
                .ToList();

            foreach (var book in books)
            {
                book.Price -= book.Price * percent / 100;
            }
            _context.SaveChanges();
        }
        public void ReserveBook(int id, string clientName)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                book.ReservedFor = clientName;
                _context.SaveChanges();
            }
        }
    }
}
