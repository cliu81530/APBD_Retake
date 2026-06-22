using System.ComponentModel;
using Microsoft.Data.SqlClient;

namespace RetakeTest1.Repositories;
using RetakeTest1.DTOs;
public class PlatformsRepository:IPlatformsRepository
{
    private readonly string _connectionString;
    public PlatformsRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
                            ?? throw new InvalidOperationException("Missing 'Default' connection string.");
    }
    
    public async Task<List<PlatformRespond>> GetAllPlatforms(string name)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        // var platforms = new List<PlatformRespond>();
        string platformCode;
        string platformName;

        await using (var platfromCommand = new SqlCommand("select Code, Name from Platforms where Name = @name "))
        {
            platfromCommand.Parameters.AddWithValue("@name", name);
            await using var platformReader = await platfromCommand.ExecuteReaderAsync();
            if (!await platformReader.ReadAsync())
            {
                return null;
            }

            platformCode = platformReader.GetString(0);
            platformName = platformReader.GetString(1);
        }
        
        var movies = new List<MovieRespond>();
        await using (var movieCommand = new SqlCommand("select m.Id, m.Title, m.Plot, m.RentalPrice," +
                                                       "c.Name, s.Name," +
                                                       "pm.LicenseCount, pm.PricePerLicense " +
                                                       "from Movies m" +
                                                       "join Categories c on c.Id = m.CategoryId" +
                                                       "join Studios s on s.Id = m.StudioId " +
                                                       "join PlatformMovies pm on pm.MovieId = m.Id" +
                                                       "join Platfroms p on p.Code = pm.PlatformCode " +
                                                       "where p.Name = @name", connection))
        {
            movieCommand.Parameters.AddWithValue("@name", name);
            await using var reader = await movieCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var movie = new MovieRespond
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Plot = reader.GetString(2),
                    RentalPrice = reader.GetDecimal(3),
                    Category = reader.GetString(4),
                    Studio = reader.GetString(5),
                    LicenseCount = reader.GetInt32(6),
                    PricePerLicense = reader.GetDecimal(7)
                };
                movies.Add(movie);
            }
        }
        var platformRespond = new PlatformRespond
        {
            Code = platformCode,
            Name = platformName,
            Movies = movies
        };
        return new List<PlatformRespond>
        {
            platformRespond
        };

    }

    public async Task CreatePlatform(CreatePlatformRequest request)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        try
        {
            await using (var codeCheck =
                         new SqlCommand("select 1 from Platforms where Code = @code", connection, transaction))
            {
                codeCheck.Parameters.AddWithValue("@code", request.Code);
                var exists = await codeCheck.ExecuteScalarAsync();
                if (exists != null)
                {
                    throw new Exception($"Code {request.Code} already exists");
                }
            }

            await using (var insertCommand = new SqlCommand("insert into Platfroms (Code, Name) values (@code, @name)",
                             connection, transaction))
            {
                insertCommand.Parameters.AddWithValue("@code", request.Code);
                insertCommand.Parameters.AddWithValue("@name", request.Name);
                await insertCommand.ExecuteNonQueryAsync();
            }

            if (request.Movies != null && request.Movies.Count > 0)
            {
                foreach (var movie in request.Movies)
                {
                    await using (var checkCommand = new SqlCommand("select count(*) from Movies where Id = @id", connection))
                    {
                        checkCommand.Parameters.AddWithValue("@id", movie.Id);
                        var exists = await checkCommand.ExecuteScalarAsync();
                        if (exists == null)
                        {
                            throw new InvalidOperationException($"Movie {movie.Id} does not exist");
                        }

                        await using (var insertCommand =
                                     new SqlCommand(
                                         "insert into PlatformMovies (MovieId, LicenseCount,PricePerLicense) values (@id, @licenseCount, @price)",
                                         connection))
                        {
                            insertCommand.Parameters.AddWithValue("@id", movie.Id);
                            insertCommand.Parameters.AddWithValue("@licenseCount", movie.LicenseCount);
                            insertCommand.Parameters.AddWithValue("@price", movie.PricePerLicense);
                            await insertCommand.ExecuteNonQueryAsync();
                        }
                        
                    }                    
                }
            }
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}