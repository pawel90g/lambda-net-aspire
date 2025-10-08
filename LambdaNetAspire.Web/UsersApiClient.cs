using LambdaNetAspire.Shared.Dtos;

namespace LambdaNetAspire.Web;

public class UsersApiClient(HttpClient httpClient)
{
    const string BaseUrl = "/users";
    public async Task CreateUserAsync(UserDto user, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(BaseUrl, user, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}