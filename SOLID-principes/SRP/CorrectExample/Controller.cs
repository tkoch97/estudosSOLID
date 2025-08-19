using System.Text.Json;
using EstudoSOLID.SRP.Model;

namespace EstudoSOLID.SRP.CorrectExample
{
  public class Controller
  {

    // O controller é responsável por receber os dados da requisição 
    // e responder ao cliente.

    private readonly Service _service;

    public Controller(Service service)
    {
      _service = service;
    }
    public string PostStudent(Student newStudent)
    {

      try
      {
        var newStudentAdded = _service.AddNewStudent(newStudent);
        return JsonSerializer.Serialize(new
        {
          success = true,
          message = "Aluno adicionado com sucesso",
          student = newStudentAdded
        });
      }
      catch (Exception ex)
      {
        return JsonSerializer.Serialize(new
        {
          success = false,
          message = $"Erro ao adicionar o estudante: {ex.Message}"
        });
      }
    }
  }
}