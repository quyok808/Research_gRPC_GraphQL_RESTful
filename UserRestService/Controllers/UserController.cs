using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedDb;
using UserRestService.DTO;
namespace UserRestService.Controllers
{

	[ApiController]
	[Route("api/[controller]")]
	public class UserController : ControllerBase
	{
		private readonly AppDbContext _db;
		public UserController(AppDbContext db) => _db = db;

		[HttpGet("{id}")]
		public async Task<IActionResult> GetUser(string id)
		{
			var user = await _db.Users.FindAsync(id);
			return user != null ? Ok(user) : NotFound();
		}

		[HttpGet()]
		public async Task<IActionResult> GetUsers()
		{
			var users = await _db.Users.ToListAsync();
			return Ok(users);
		}

		[HttpPost]
		public async Task<IActionResult> PostUser([FromBody] UserDto input)
		{
			var userId = Guid.NewGuid().ToString();
			var user = new User
			{
				Id = userId,
				Name = input.Name
			};

			await _db.Users.AddAsync(user);
			await _db.SaveChangesAsync();

			return Ok(user);
		}
		[HttpPut("{id}")]
		public async Task<IActionResult> PutUser([FromBody] UserDto input, [FromRoute] Guid id)
		{
			var user = await _db.Users.FirstOrDefaultAsync(p => p.Id.Equals(id.ToString()));
			if (user == null)
			{
				return NotFound(new { message = $"User with id {id} not found" });
			}

			user.Name = input.Name;
			_db.Users.Update(user);
			await _db.SaveChangesAsync();

			return Ok(user);
		}

	}

}
