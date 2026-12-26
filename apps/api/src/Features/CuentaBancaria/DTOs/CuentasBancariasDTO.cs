namespace Features.CuentaBancaria.DTOs;

public class CuentaBancariaCreateDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;
}

public class CuentaBancariaUpdateDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Activa { get; set; }
}

public class CuentaBancariaReadDTO
{
    public int IdCuentaBancaria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Activa { get; set; }
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}