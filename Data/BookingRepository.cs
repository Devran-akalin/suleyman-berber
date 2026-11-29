using Npgsql;
using SuleymanBerber.Models;

namespace SuleymanBerber.Data;

public sealed class BookingRepository(IConfiguration configuration)
{
    private string ConnectionString => configuration["DATABASE_URL"] ?? configuration.GetConnectionString("Bookings")
        ?? new NpgsqlConnectionStringBuilder
        {
            Host = configuration["PGHOST"], Port = int.Parse(configuration["PGPORT"] ?? "5432"),
            Database = configuration["PGDATABASE"], Username = configuration["PGUSER"], Password = configuration["PGPASSWORD"]
        }.ConnectionString;

    public async Task<HashSet<TimeOnly>> GetTimesAsync(DateOnly day)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand("SELECT booking_time FROM bookings WHERE booking_date=@day", connection);
        command.Parameters.AddWithValue("day", day);
        await using var reader = await command.ExecuteReaderAsync();
        var times = new HashSet<TimeOnly>();
        while (await reader.ReadAsync()) times.Add(reader.GetFieldValue<TimeOnly>(0));
        return times;
    }

    private async Task<NpgsqlConnection> OpenAsync()
    {
        var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("""
            CREATE TABLE IF NOT EXISTS bookings (
                id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                customer_name VARCHAR(70) NOT NULL,
                phone VARCHAR(20) NOT NULL,
                service VARCHAR(40) NOT NULL,
                booking_date DATE NOT NULL,
                booking_time TIME NOT NULL,
                status VARCHAR(20) NOT NULL DEFAULT 'Bekliyor',
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                CONSTRAINT unique_booking_slot UNIQUE (booking_date, booking_time)
            );
            """, connection);
        await command.ExecuteNonQueryAsync();
        return connection;
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand("SELECT id, customer_name, phone, service, booking_date, booking_time, status, created_at FROM bookings ORDER BY booking_date, booking_time", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<Booking>();
        while (await reader.ReadAsync()) rows.Add(Read(reader));
        return rows;
    }

    public async Task<bool> IsSlotTakenAsync(DateOnly date, TimeOnly time, int exceptId = 0)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand("SELECT EXISTS (SELECT 1 FROM bookings WHERE booking_date=@date AND booking_time=@time AND id<>@id)", connection);
        command.Parameters.AddWithValue("date", date);
        command.Parameters.AddWithValue("time", time);
        command.Parameters.AddWithValue("id", exceptId);
        return (bool)(await command.ExecuteScalarAsync() ?? false);
    }

    public async Task AddAsync(Booking booking)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand("INSERT INTO bookings(customer_name,phone,service,booking_date,booking_time) VALUES(@name,@phone,@service,@date,@time)", connection);
        AddFields(command, booking);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<Booking?> FindAsync(int id)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand("SELECT id, customer_name, phone, service, booking_date, booking_time, status, created_at FROM bookings WHERE id=@id", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Read(reader) : null;
    }

    public async Task UpdateAsync(Booking booking)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand("UPDATE bookings SET customer_name=@name,phone=@phone,service=@service,booking_date=@date,booking_time=@time,status=@status WHERE id=@id", connection);
        AddFields(command, booking);
        command.Parameters.AddWithValue("status", booking.Status);
        command.Parameters.AddWithValue("id", booking.Id);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand("DELETE FROM bookings WHERE id=@id", connection);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync();
    }

    private static void AddFields(NpgsqlCommand command, Booking booking)
    {
        command.Parameters.AddWithValue("name", booking.CustomerName.Trim());
        command.Parameters.AddWithValue("phone", booking.Phone.Trim());
        command.Parameters.AddWithValue("service", booking.Service);
        command.Parameters.AddWithValue("date", booking.Date);
        command.Parameters.AddWithValue("time", booking.Time);
    }

    private static Booking Read(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), CustomerName = reader.GetString(1), Phone = reader.GetString(2),
        Service = reader.GetString(3), Date = reader.GetFieldValue<DateOnly>(4),
        Time = reader.GetFieldValue<TimeOnly>(5), Status = reader.GetString(6), CreatedAt = reader.GetDateTime(7)
    };
}
