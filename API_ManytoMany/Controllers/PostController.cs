using API_ManytoMany.Infrastructure;
using API_ManytoManySln.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ManytoMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly PostService _postService;
        public PostController(PostService postService)
        {
            _postService= postService;
        }
        [HttpGet]
        public async Task<ActionResult<Post>> GetAllUsers()
        {
            var posts = await _postService.GetAllUsers();
            return Ok(posts);
        }

        [HttpPost]
        public async Task<ActionResult<Post>> AddUser(Post post)
        {
            await _postService.AddUser(post);
            return Ok(post);
        }
      
        [HttpPut]
        public async Task<ActionResult> UpdateUser(int id, Post post)
        {
            await _postService.UpdateUser(id, post);
            return NoContent();
        }



    }
}
