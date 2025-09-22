using SharedDb;

namespace UserGraphQL.GraphQL
{
	public class Mutation
	{
		public async Task<User> CreateUser(AppDbContext db, string name)
		{
			var user = new User
			{
				Id = Guid.NewGuid().ToString(),
				Name = name
			};

			db.Users.Add(user);
			await db.SaveChangesAsync();
			return user;
		}

		public async Task<User?> UpdateUser(AppDbContext db, string id, string name)
		{
			var user = await db.Users.FindAsync(id);
			if (user == null) return null;

			user.Name = name;
			db.Users.Update(user);
			await db.SaveChangesAsync();
			return user;
		}

		public async Task<bool> DeleteUser(AppDbContext db, string id)
		{
			var user = await db.Users.FindAsync(id);
			if (user == null) return false;

			db.Users.Remove(user);
			await db.SaveChangesAsync();
			return true;
		}
	}
}
