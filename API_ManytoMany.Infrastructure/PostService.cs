using API_ManytoMany.Application;
using API_ManytoManySln.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManytoMany.Infrastructure
{
    public class PostService
    {
        private readonly IUserPost<Post, int> _userPost;

        public PostService(IUserPost<Post, int> userpost)
        {
            _userPost = userpost;
        }

        public async Task<IEnumerable<Post>> GetAllUsers()
        {
            return await _userPost.GetAll();
        }

        public async Task<Post> GetByUserId(int id)
        {
            return await _userPost.GetById(id);
        }

        public async Task<Post> AddUser(Post post)
        {
            return await _userPost.Add(post);
        }

        public async Task UpdateUser(int id, Post post)
        {
            await _userPost.Update(id, post);
        }
    }
}
