using SharedDb;

namespace UserGraphQL.GraphQL
{
	public class Query
	{
		public IQueryable<User> GetUsers(AppDbContext context) =>
		   context.Users;
		public User? GetUserById(AppDbContext db, string id)
		{
			try
			{
				return db.Users.FirstOrDefault(u => u.Id.Equals(id));
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error in GetUserById: {ex.Message}");
				throw;
			}
		}
	}
}
