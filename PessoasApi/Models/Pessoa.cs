namespace PessoasApi.Models;

public class Pessoa
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public double Peso { get; set; }
    public double Altura { get; set; }
    public int Idade { get; set; }

    public double IMC => Altura > 0 ? Peso / (Altura * Altura) : 0;
}