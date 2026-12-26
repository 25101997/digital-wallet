using Features.CuentaBancaria.DTOs;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Features.CuentaBancaria.Controllers;

[ApiController]
[Route("api")]
public class CuentaBancariaUpdateController : ControllerBase
{
    private readonly PostgreSqlConnectionFactory _connectionFactory;

    public CuentaBancariaUpdateController(PostgreSqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }


    [HttpPut("actualizar-cuenta-bancaria/{idCuenta:int}")]
    public async Task<IActionResult> Update(
        int idCuenta,
        [FromBody] CuentaBancariaUpdateDTO dto
    )
    {
        if (idCuenta <= 0)
        {
            return BadRequest(new
            {
                mensaje = "El id de la cuenta bancaria no es válido."
            });
        }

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
                SELECT dw.actualizar_cuenta_bancaria(
                    @p_id_cuenta,
                    @p_nombre,
                    @p_tipo,
                    @p_activa
                );
            ";

            await using var command = new NpgsqlCommand(sql, connection);

            command.Parameters.AddWithValue("@p_id_cuenta", idCuenta);
            command.Parameters.AddWithValue("@p_nombre", dto.Nombre.Trim());
            command.Parameters.AddWithValue("@p_tipo", dto.Tipo.Trim());
            command.Parameters.AddWithValue("@p_activa", dto.Activa);

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                mensaje = "Cuenta actualizada correctamente."
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            return BadRequest(new
            {
                mensaje = "Ya existe una cuenta con ese nombre."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensaje = "Error interno al actualizar la cuenta.",
                detalle = ex.Message
            });
        }
    }

    [HttpPatch("activar-cuenta-bancaria/{idCuenta:int}")]
    public async Task<IActionResult> Activar(int idCuenta)
    {
        if (idCuenta <= 0)
            return BadRequest(new { mensaje = "El id de la cuenta bancaria no es válido." });

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string sql = @"
                SELECT dw.activar_cuenta_bancaria(@p_id);
            ";

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@p_id", idCuenta);

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                mensaje = "Cuenta activada bancaria correctamente."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensaje = "Error interno al activar la cuenta bancaria.",
                detalle = ex.Message
            });
        }
    }

    [HttpPatch("desactivar-cuenta-bancaria/{idCuenta:int}")]
    public async Task<IActionResult> Desactivar(int idCuenta)
    {
        if (idCuenta <= 0)
            return BadRequest(new { mensaje = "El id de la cuenta bancaria no es válido." });

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string sql = @"
                SELECT dw.desactivar_cuenta_bancaria(@p_id);
            ";

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@p_id", idCuenta);

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                mensaje = "Cuenta bancaria desactivada correctamente."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensaje = "Error interno al desactivar la cuenta bancaria.",
                detalle = ex.Message
            });
        }
    }
}