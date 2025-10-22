namespace KronbarAPI.Services;

using Microsoft.Azure.Services.AppAuthentication;

public class AzureSqlAuthTokenService : IDBAuthTokenService
{
    public async Task<string> GetToken()
    {
        var provider = new AzureServiceTokenProvider();
        var token = await provider.GetAccessTokenAsync("https://database.windows.net/"); //is this right?
        return token;
    } 
}