using Grpc.Core;
using SharedDb;
using UserService.Protos;

namespace UserService.Services
{
	public class UserServiceImpl : UserService.Protos.UserService.UserServiceBase
	{
		private readonly AppDbContext _db;
		public UserServiceImpl(AppDbContext db) => _db = db;

		public override async Task<UserReply> GetUser(UserRequest request, ServerCallContext context)
		{
			var user = await _db.Users.FindAsync(request.Id);

			if (user == null)
				return new UserReply { Id = "Not found", Name = "Not Found" };

			return new UserReply { Id = user.Id.ToString(), Name = user.Name };
		}

		public override async Task<UserReply> CreateUser(CreateUserRequest request, ServerCallContext context)
		{
			var user = new User { Id = Guid.NewGuid().ToString(), Name = request.Name };
			_db.Users.Add(user);
			await _db.SaveChangesAsync();

			return new UserReply { Id = user.Id.ToString(), Name = user.Name };
		}

		public override async Task<UserReply> UpdateUser(UpdateUserRequest request, ServerCallContext context)
		{
			var user = await _db.Users.FindAsync(request.Id);
			if (user == null)
				throw new RpcException(new Status(StatusCode.NotFound, "User not found"));

			user.Name = request.Name;
			_db.Users.Update(user);
			await _db.SaveChangesAsync();

			return new UserReply { Id = user.Id.ToString(), Name = user.Name };
		}

		public override async Task<DeleteUserReply> DeleteUser(UserRequest request, ServerCallContext context)
		{
			var user = await _db.Users.FindAsync(request.Id);
			if (user == null)
				throw new RpcException(new Status(StatusCode.NotFound, "User not found"));

			_db.Users.Remove(user);
			await _db.SaveChangesAsync();

			return new DeleteUserReply { Success = true };
		}
	}
}
