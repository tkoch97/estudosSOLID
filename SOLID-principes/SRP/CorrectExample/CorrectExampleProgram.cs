namespace EstudoSOLID.SRP.CorrectExample
{
  public class CorrectExampleProgram
  {
    static void Main(string[] args)
    {
      // No código a seguir podemos abservar a cadeia de dependêndias, 
      // onde cada método vai ter sua função específica, Controlador chama o 
      // serviço e o serviço chama o repositório
      var repository = new Repository();
      var service = new Service(repository);
      var controller = new Controller(service);

      var studentAdded = controller.PostStudent(MockNewData.newStudent);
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