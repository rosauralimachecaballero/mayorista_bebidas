using mayorista_bebidas.Models;
using Npgsql;

namespace mayorista_bebidas.Services;

public class ClienteService
{
    private readonly string _connectionString;

    public ClienteService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SupabaseConnection")
            ?? throw new InvalidOperationException("No se encontró ConnectionStrings:SupabaseConnection en la configuración.");
    }

    public async Task<List<Cliente>> ObtenerTodosAsync(bool soloActivos = false)
    {
        var clientes = new List<Cliente>();

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var sql = soloActivos
            ? "SELECT id, nombre, telefono, email, activo, creado_en FROM public.clientes WHERE activo = @activo ORDER BY id DESC;"
            : "SELECT id, nombre, telefono, email, activo, creado_en FROM public.clientes ORDER BY id DESC;";

        await using var cmd = new NpgsqlCommand(sql, conn);

        if (soloActivos)
        {
            cmd.Parameters.AddWithValue("@activo", true);
        }

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            clientes.Add(new Cliente
            {
                Id = reader.GetInt32(0),
                Nombre = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                Telefono = reader.IsDBNull(2) ? null : reader.GetString(2),
                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                Activo = !reader.IsDBNull(4) && reader.GetBoolean(4),
                CreadoEn = reader.IsDBNull(5) ? DateTime.MinValue : reader.GetDateTime(5)
            });
        }

        return clientes;
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = """
            SELECT id, nombre, telefono, email, activo, creado_en
            FROM public.clientes
            WHERE id = @id;
            """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new Cliente
        {
            Id = reader.GetInt32(0),
            Nombre = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
            Telefono = reader.IsDBNull(2) ? null : reader.GetString(2),
            Email = reader.IsDBNull(3) ? null : reader.GetString(3),
            Activo = !reader.IsDBNull(4) && reader.GetBoolean(4),
            CreadoEn = reader.IsDBNull(5) ? DateTime.MinValue : reader.GetDateTime(5)
        };
    }

    public async Task<int> CrearAsync(Cliente cliente)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = """
            INSERT INTO public.clientes (nombre, telefono, email, activo)
            VALUES (@nombre, @telefono, @email, @activo)
            RETURNING id;
            """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", cliente.Nombre.Trim());
        cmd.Parameters.AddWithValue("@telefono", (object?)cliente.Telefono?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)cliente.Email?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@activo", cliente.Activo);

        var result = await cmd.ExecuteScalarAsync();
        return result is int id ? id : Convert.ToInt32(result);
    }

    public async Task<bool> ActualizarAsync(Cliente cliente)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = """
            UPDATE public.clientes
            SET nombre = @nombre,
                telefono = @telefono,
                email = @email,
                activo = @activo
            WHERE id = @id;
            """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", cliente.Id);
        cmd.Parameters.AddWithValue("@nombre", cliente.Nombre.Trim());
        cmd.Parameters.AddWithValue("@telefono", (object?)cliente.Telefono?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)cliente.Email?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@activo", cliente.Activo);

        var filasAfectadas = await cmd.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> DarBajaLogicaAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = """
            UPDATE public.clientes
            SET activo = false
            WHERE id = @id;
            """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        var filasAfectadas = await cmd.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> HabilitarAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = """
            UPDATE public.clientes
            SET activo = true
            WHERE id = @id;
            """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        var filasAfectadas = await cmd.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }
}
