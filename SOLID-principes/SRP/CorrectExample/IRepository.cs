using EstudoSOLID.SRP.Model;

namespace EstudoSOLID.SRP.CorrectExample
{
  public interface IRepository
  {
    Student AddNewStudent(Student newStudentData);
  }
}