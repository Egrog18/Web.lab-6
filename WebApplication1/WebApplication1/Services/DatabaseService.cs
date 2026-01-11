using MySql.Data.MySqlClient;
using WebApi.Models;
using System;
using WebApi.Repositories;

namespace WebApi.Services
{
    public class DatabaseService : ICarRepository
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MySql");
        }

        // ======== CARS ========

        public List<Car> GetCars()
        {
            var cars = new List<Car>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = "SELECT * FROM cars";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            int dealerIdOrd = reader.GetOrdinal("dealer_id");

            while (reader.Read())
            {
                var car = new Car
                {
                    Id = reader.GetInt32("id"),
                    Firm = reader.GetString("firm"),
                    Model = reader.GetString("model"),
                    Year = reader.GetInt32("year"),
                    Power = reader.GetInt32("power"),
                    Color = reader.GetString("color"),
                    Price = reader.GetDecimal("price"),
                    DealerId = reader.IsDBNull(dealerIdOrd)
                        ? (int?)null
                        : reader.GetInt32(dealerIdOrd)
                };

                cars.Add(car);
            }

            return cars;
        }

        public Car? GetCarById(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = "SELECT * FROM cars WHERE id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                int dealerIdOrd = reader.GetOrdinal("dealer_id");

                return new Car
                {
                    Id = reader.GetInt32("id"),
                    Firm = reader.GetString("firm"),
                    Model = reader.GetString("model"),
                    Year = reader.GetInt32("year"),
                    Power = reader.GetInt32("power"),
                    Color = reader.GetString("color"),
                    Price = reader.GetDecimal("price"),
                    DealerId = reader.IsDBNull(dealerIdOrd)
                        ? (int?)null
                        : reader.GetInt32(dealerIdOrd)
                };
            }

            return null;
        }

        // Создание машины
        public int CreateCar(Car car)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = @"
                INSERT INTO cars (firm, model, year, power, color, price, dealer_id)
                VALUES (@firm, @model, @year, @power, @color, @price, @dealer_id);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@firm", car.Firm);
            cmd.Parameters.AddWithValue("@model", car.Model);
            cmd.Parameters.AddWithValue("@year", car.Year);
            cmd.Parameters.AddWithValue("@power", car.Power);
            cmd.Parameters.AddWithValue("@color", car.Color);
            cmd.Parameters.AddWithValue("@price", car.Price);
            cmd.Parameters.AddWithValue("@dealer_id",
                (object?)car.DealerId ?? DBNull.Value);

            var result = cmd.ExecuteScalar();
            int newId = Convert.ToInt32(result);
            car.Id = newId;

            return newId;
        }

        // Обновление машины
        public bool UpdateCar(Car car)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = @"
                UPDATE cars
                SET firm = @firm,
                    model = @model,
                    year = @year,
                    power = @power,
                    color = @color,
                    price = @price,
                    dealer_id = @dealer_id
                WHERE id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@firm", car.Firm);
            cmd.Parameters.AddWithValue("@model", car.Model);
            cmd.Parameters.AddWithValue("@year", car.Year);
            cmd.Parameters.AddWithValue("@power", car.Power);
            cmd.Parameters.AddWithValue("@color", car.Color);
            cmd.Parameters.AddWithValue("@price", car.Price);
            cmd.Parameters.AddWithValue("@dealer_id",
                (object?)car.DealerId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", car.Id);

            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }

        // Удаление машины
        public bool DeleteCar(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = "DELETE FROM cars WHERE id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }

        // ======== DEALERS ========

        public List<Dealer> GetDealers()
        {
            var list = new List<Dealer>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = "SELECT * FROM dealers";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Dealer
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    City = reader.GetString("city"),
                    Address = reader.GetString("address"),
                    Area = reader.GetString("area"),
                    Rating = reader.GetDecimal("rating")
                });
            }

            return list;
        }

        public Dealer? GetDealerById(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = "SELECT * FROM dealers WHERE id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Dealer
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    City = reader.GetString("city"),
                    Address = reader.GetString("address"),
                    Area = reader.GetString("area"),
                    Rating = reader.GetDecimal("rating")
                };
            }

            return null;
        }

        // Создание дилера
        public int CreateDealer(Dealer dealer)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = @"
                INSERT INTO dealers (name, city, address, area, rating)
                VALUES (@name, @city, @address, @area, @rating);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", dealer.Name);
            cmd.Parameters.AddWithValue("@city", dealer.City);
            cmd.Parameters.AddWithValue("@address", dealer.Address);
            cmd.Parameters.AddWithValue("@area", dealer.Area);
            cmd.Parameters.AddWithValue("@rating", dealer.Rating);

            var result = cmd.ExecuteScalar();
            int newId = Convert.ToInt32(result);
            dealer.Id = newId;

            return newId;
        }

        // Обновление дилера
        public bool UpdateDealer(Dealer dealer)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = @"
                UPDATE dealers
                SET name = @name,
                    city = @city,
                    address = @address,
                    area = @area,
                    rating = @rating
                WHERE id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", dealer.Name);
            cmd.Parameters.AddWithValue("@city", dealer.City);
            cmd.Parameters.AddWithValue("@address", dealer.Address);
            cmd.Parameters.AddWithValue("@area", dealer.Area);
            cmd.Parameters.AddWithValue("@rating", dealer.Rating);
            cmd.Parameters.AddWithValue("@id", dealer.Id);

            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }

        // Удаление дилера
        public bool DeleteDealer(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string query = "DELETE FROM dealers WHERE id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }
    }
}
