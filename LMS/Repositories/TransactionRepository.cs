using LMS.Data;
using LMS.Models;

namespace LMS.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly LibraryDbContext _context;

        public TransactionRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Transaction> GetAll() => _context.Transactions.ToList();
        public Transaction GetById(int id) => _context.Transactions.FirstOrDefault(x => x.TransactionId == id);

        public void IssueBook(Transaction transaction)
        {
            transaction.IssueDate = DateTime.Now;
            transaction.Status = true;
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
        }

        public void ReturnBook(int id)
        {
            var data = _context.Transactions.FirstOrDefault(x => x.TransactionId == id);
            if (data != null)
            {
                data.ReturnDate = DateTime.Now;
                data.Status = false;
                _context.SaveChanges();
            }
        }
    }
}