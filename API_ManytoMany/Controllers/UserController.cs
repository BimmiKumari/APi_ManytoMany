using API_ManytoMany.Domain;
using API_ManytoMany.Infrastructure;
using API_ManytoManySln.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ManytoMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService )
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<User>> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpPost]
        public async Task<ActionResult<User>> AddUser(User user)
        {
            await _userService.AddUser(user);
            return Ok(user);
        }
        //ActionResult give ok and all other function like Ok
        [HttpPut]
        public async Task<ActionResult> UpdateUser(int id,User user)
        {
            await _userService.UpdateUser(id, user);
            return NoContent();
        }
        [HttpGet("by-name/{title}")]
        public async Task<ActionResult<IEnumerable<Post>>> GetPostsByTitke(string title)
        {
            return Ok(await _userService.GetPosttitle(title));
        }

        [HttpGet("by-name/{userName}/posts")]
        public async Task<ActionResult<IEnumerable<Post>>> GetPostsByUserName(string userName)
        {
            var posts = await _userService.GetPostbyuser(userName);
            return posts.Any() ? Ok(posts) : NoContent();
        }

        [HttpPost("{userId:int}/posts/{postId:int}")]
        public async Task<ActionResult<UserPost>> AddUserPst(int userId, int postId, [FromQuery] bool isAuthor = false)
        {
            var link = await _userService.AddUserPost(userId, postId, isAuthor);
            return Created(string.Empty, link);
        }
        [HttpPost("posts/{username}")]
        public async Task<ActionResult<Post>> Addpostwithuser([FromBody] Post post, [FromRoute] string username)
        {
            await _userService.Addpostwthuser(post, username);
            return Ok(post);
        }


    }
}
