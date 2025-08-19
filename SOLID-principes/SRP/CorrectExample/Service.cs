using EstudoSOLID.SRP.Model;

namespace EstudoSOLID.SRP.CorrectExample
{
  public class Service(IRepository _repository)
  {

    // O service recebe os dados da requisição enviados pelo controller, 
    // aplica a regra de negócio e envia para o repository.
    // Então retorna a resposta para o controller.
    public Student AddNewStudent(Student newStudentData)
    {
      if (string.IsNullOrWhiteSpace(newStudentData.Name) ||
          string.IsNullOrWhiteSpace(newStudentData.Class))
      {
        throw new Exception("Nome e Turma do aluno precisam ser preenchidos.");
      }
      else
      {
        return _repository.AddNewStudent(newStudentData);
      }
    }
  }
}