namespace GroupFlow.Services;

public static class JoinCodeGenerator
{
  private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

  public static string Generate(int length = 6)
  {
    Random random = new Random();
    char[] code = new char[length];

    for (int i =0; i < length; i++)
    {
      code[i] = Characters[random.Next(Characters.Length)];
    
    }
    return new string(code);
  }
  
}