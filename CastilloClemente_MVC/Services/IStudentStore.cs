using CastilloClemente_MVC.Models;

namespace CastilloClemente_MVC.Services;

public interface IStudentStore
{
    IReadOnlyList<Student> GetAll();
    Student? Find(int id);
    void Add(Student student);
}
