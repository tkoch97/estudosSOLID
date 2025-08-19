using EstudoSOLID.SRP.Model;

namespace EstudoSOLID.SRP
{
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
      new Student {
        RA = 4,
        Name = "Miguel Lima",
        Class = "101"
      }
    ];
  };
}