namespace KronbarAPI.Services;

public interface IDBAuthTokenService
{
    Task<string> GetToken();
}