using System;
using System.IO;
using System.Threading.Tasks;
using SQLite;

namespace EnvisionDnD.Services
{
    public class DatabaseService
    {
        private readonly string _dbFileName = "characters.db";
        private readonly string _dbPath;
        private SQLiteAsyncConnection? _connection;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, _dbFileName);
        }

        private async Task EnsureDatabaseCopiedAsync()
        {
            if (!File.Exists(_dbPath))
            {
                using var src = await FileSystem.OpenAppPackageFileAsync(_dbFileName);
                using var dst = File.Create(_dbPath);
                await src.CopyToAsync(dst);
            }
        }

        public async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (_connection is not null) return _connection;

            await EnsureDatabaseCopiedAsync();

            var conn = new SQLiteAsyncConnection(
                _dbPath,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex
            );

            await conn.ExecuteAsync("PRAGMA foreign_keys = ON;");

            _connection = conn;
            return _connection;
        }

        public async Task InitializeAsync()
        {
            await GetConnectionAsync();
        }


        public async Task ResetFromBundleAsync()
        {
            var tmp = Path.Combine(FileSystem.CacheDirectory, $"reset_{Guid.NewGuid():N}.db");
            using (var src = await FileSystem.OpenAppPackageFileAsync(_dbFileName))
            using (var dst = File.Create(tmp))
                await src.CopyToAsync(dst);

            if (_connection is not null)
            {
                await _connection.CloseAsync();
                _connection = null;
            }

            File.Copy(tmp, _dbPath, overwrite: true);
            File.Delete(tmp);
        }
    }
}
