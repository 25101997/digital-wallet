using Features.CuentaBancaria.DTOs;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;

namespace Features.CuentaBancaria.Controllers;

[ApiController]
[Route("api")]
public class CuentaBancariaCreateController : ControllerBase
{
    private readonly PostgreSqlConnectionFactory _connectionFactory;

    public CuentaBancariaCreateController(PostgreSqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpPost("crear-cuenta-bancaria")]
    public async Task<IActionResult> Create([FromBody] CuentaBancariaCreateDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            return BadRequest(new
            {
                mensaje = "El nombre de la cuenta bancaria es obligatorio."
            });
        }

        if (string.IsNullOrWhiteSpace(dto.Tipo))
        {
            return BadRequest(new
            {
                mensaje = "El tipo de cuenta bancaria es obligatorio."
            });
        }

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string sql = @"
                SELECT dw.crear_cuenta_bancaria(
                    @p_nombre,
                    @p_tipo,
                    @p_activa
                );
            ";

            await using var command = new NpgsqlCommand(sql, connection);

            command.Parameters.AddWithValue("@p_nombre", dto.Nombre.Trim());
            command.Parameters.AddWithValue("@p_tipo", dto.Tipo.Trim());
            command.Parameters.AddWithValue("@p_activa", dto.Activa);

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                mensaje = "Cuenta bancaria creada correctamente."
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            return BadRequest(new
            {
                mensaje = "Ya existe una cuenta bancaria con ese nombre."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensaje = "Error interno al crear la cuenta bancaria.",
                detalle = ex.Message
            });
        }
    }
}