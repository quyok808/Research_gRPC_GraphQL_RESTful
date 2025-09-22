using Grpc.Net.Client;
using UserService.Protos;

namespace Services;

public class OrderService
{
	private readonly UserService.Protos.UserService.UserServiceClient _userClient;


	public OrderService()
	{
		var channel = GrpcChannel.ForAddress("http://localhost:5200");
		_userClient = new UserService.Protos.UserService.UserServiceClient(channel);
	}

	public async Task<string> CreateOrderAsync(string userId)
	{
		var user = await _userClient.GetUserAsync(new UserRequest { Id = userId });
		return $"Order created for user: {user.Name} (Id={user.Id}, Name={user.Name})";
	}
}
