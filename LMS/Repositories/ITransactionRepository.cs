using LMS.Models;

namespace LMS.Repositories
{
    public interface ITransactionRepository
    {
        List<Transaction> GetAll();
        Transaction GetById(int id);
        void IssueBook(Transaction transaction);
        void ReturnBook(int id);
    }
}