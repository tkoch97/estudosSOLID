using EstudoSOLID.SRP.Model;

namespace EstudoSOLID.SRP.CorrectExample
{
  public class Repository : IRepository
  {
    // O repository recebe os dados já filtrados pelo service e lida 
    // com a persistência de dados no banco, 
    // lidando com a responsabilidade de criar, alterar, deletar ou pegar dados do banco
    private static readonly List<Student> studentsDb = MockDataBase.StudentsList;
    public Student AddNewStudent(Student newStudentdata)
    {
      var newStudent = new Student()
      {
        RA = studentsDb.Count + 1,
        Name = newStudentdata.Name,
        Class = newStudentdata.Class
      };

      studentsDb.Add(newStudent);
      return newStudent;
    }
  }
}