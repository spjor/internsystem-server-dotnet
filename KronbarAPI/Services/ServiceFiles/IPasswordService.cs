namespace KronbarAPI.Services;

public interface IHashingService
{
    string GenerateSalt();
    string HashPassword(string password, string salt);

    bool VerifyPassword(string hash,string salt, string password);
}

public interface IEncryptionService
{
    
}