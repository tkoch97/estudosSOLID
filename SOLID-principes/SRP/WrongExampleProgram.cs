using EstudoSOLID.SRP.Model;

namespace EstudoSOLID.SRP
{
  public class StudentService
  {
    // Exemplo de classe que não segue o princípio de responsabilide única do SOLID. 
    // Ao invés de lidar apenas com as regras de negócio, ela está também atuando na persistência de dados e 
    // sendo porta de entrada e de resposta das "requisições".
    private static readonly List<Student> studentsDb = MockDataBase.StudentsList;
    public string AddNewStudent(Student newStudentData)
    {
      if (newStudentData.Name == null || newStudentData.Class == null)
      {
        return "Nome e Turma do aluno precisam ser preenchidos.";
      }
      else
      {
        var newStudent = new Student()
        {
          RA = studentsDb.Count + 1,
          Name = newStudentData.Name,
          Class = newStudentData.Class
        };

        studentsDb.Add(newStudent);
        return $"Aluno {newStudent.Name} adicionado com sucesso!";
      }

    }
  };

  // public class WrongExampleProgram
  // {
  //   static void Main(string[] args)
  //   {
  //     var studentAdded = new StudentService().AddNewStudent(MockNewData.newStudent);
  //     Console.WriteLine(studentAdded);
  //     Console.WriteLine
  //     (
  //       $"Lista de alunos atualizada:\n{string.Join(
  //         Environment.NewLine, MockDataBase.StudentsList.Select(
  //           s => $"RA: {s.RA}, Nome: {s.Name}, Turma: {s.Class}"
  //           )
  //         )}"
  //     );
  //   }
  // }
}
