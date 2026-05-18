using LMS.Data;
using LMS.Models;

namespace LMS.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly LibraryDbContext _context;

        public StudentRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll() => _context.Students.ToList();
        public Student GetById(int id) => _context.Students.FirstOrDefault(x => x.StudentId == id);

        public void Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }
    }
}