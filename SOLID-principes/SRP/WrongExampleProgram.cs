using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.VisualBasic;

namespace EstudoSOLID.SRP
{

  public class Student()
  {
    public int RA { get; init; }
    public required string Name { get; set; }
    public required string Class { get; set; }
  }

  public static class MockDataBase
  {
    public static readonly List<Student> StudentsList = [
      new Student {
        RA = 1,
        Name = "Thiago Koch",
        Class = "101"
      },
      new Student {
        RA = 2,
        Name = "Nícolas Serrano",
        Class = "101"
      },
      new Student {
        RA = 3,
        Name = "Gabriel Sales",
        Class = "101"
      },
    ];
  };

  public class StudentService
  {

    // Exemplo de classe que não segue o princípio de responsabilide única do SOLID. 
    // Ao invés de lidar apenas com as regras de negócio, ela está também atuando na persistência de dados e 
    // também sendo porta de entrada e de resposta das requisições.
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

  public class MockNewData
  {
    public static readonly Student newStudent = new()
    {
      RA = 4,
      Name = "Miguel Lima",
      Class = "101"
    };
  }


  public class WrongExampleProgram
  {
    static void Main(string[] args)
    {
      var studentAdded = new StudentService().AddNewStudent(MockNewData.newStudent);
      Console.WriteLine(studentAdded);
      Console.WriteLine
      (
        $"Lista de alunos atualizada:\n{string.Join(
          Environment.NewLine, MockDataBase.StudentsList.Select(
            s => $"RA: {s.RA}, Nome: {s.Name}, Turma: {s.Class}"
            )
          )}"
      );
    }
  }
}
