using Features.CuentaBancaria.DTOs;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;

namespace Features.CuentaBancaria.Controllers;

[ApiController]
[Route("api")]
public class CuentaBancariaReadController : ControllerBase
{
    private readonly PostgreSqlConnectionFactory _connectionFactory;

    public CuentaBancariaReadController(PostgreSqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpGet("read-cuentas-bancaria")]
    public async Task<IActionResult> GetAll()
    {
        var cuentas = new List<CuentaBancariaReadDTO>();

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string sql = "SELECT * FROM dw.listar_cuentas_bancarias();";

            await using var command = new NpgsqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                cuentas.Add(new CuentaBancariaReadDTO
                {
                    IdCuentaBancaria = reader.GetInt32(reader.GetOrdinal("id_cuenta_bancaria")),
                    Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                    Tipo = reader.GetString(reader.GetOrdinal("tipo")),
                    Activa = reader.GetBoolean(reader.GetOrdinal("activa")),
                    Created = reader.GetDateTime(reader.GetOrdinal("created")),
                    Updated = reader.GetDateTime(reader.GetOrdinal("updated"))
                });
            }

            return Ok(cuentas);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensaje = "Error interno al obtener las cuentas bancarias.",
                detalle = ex.Message
            });
        }
    }

    [HttpGet("cuenta-bancaria/{idCuenta:int}")]
    public async Task<IActionResult> GetById(int idCuenta)
    {
        if (idCuenta <= 0)
            return BadRequest(new { mensaje = "El id de la cuenta no es válido." });

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string sql = "SELECT * FROM dw.obtener_cuenta_bancaria_por_id(@p_id);";

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@p_id", idCuenta);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return NotFound(new { mensaje = "La cuenta bancaria no existe." });

            var cuenta = new CuentaBancariaReadDTO
            {
                IdCuentaBancaria = reader.GetInt32(reader.GetOrdinal("id_cuenta_bancaria")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                Tipo = reader.GetString(reader.GetOrdinal("tipo")),
                Activa = reader.GetBoolean(reader.GetOrdinal("activa")),
                Created = reader.GetDateTime(reader.GetOrdinal("created")),
                Updated = reader.GetDateTime(reader.GetOrdinal("updated"))
            };

            return Ok(cuenta);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensaje = "Error interno al obtener la cuenta bancaria.",
                detalle = ex.Message
            });
        }
    }
}