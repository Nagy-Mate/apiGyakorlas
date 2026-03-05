using System.ComponentModel.DataAnnotations;

namespace Vizibicikli.Data;

public class Szemelyek
{
    [Key]
    public int Id { get; set; }
    public string Nev { get; set; }
    public char Azonosito { get; set; }
    public int Kora { get; set; }
    public int Kperc { get; set; }
    public int Vora { get; set; }
    public int Vperc { get; set; }
}
