// C#
public class Usuario
{
    // ... propriedades ...

    public Usuario() { }

    public Usuario(string nome, string email)
    {
        Nome = nome;
        Email = email;
    }

    public Usuario(string nome, string email, string senha) : this(email, senha)
    {
        Nome = nome;
    }
}