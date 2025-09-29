using API_ManytoMany.Application;
using API_ManytoManySln.Domain;
using API_ManytoMany.Domain;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManytoMany.Infrastructure
{
    public class UserService
    {
        private readonly UserRepo _userPost;

        public UserService(UserRepo userpost)
        {
            _userPost = userpost;
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _userPost.GetAll();
        }

        public async Task<User> GetByUserId(int id)
        {
            return await _userPost.GetById(id);
        }

        public async Task<User> AddUser(User user)
        {
            return await _userPost.Add(user);
        }

        public async Task UpdateUser(int id, User user)
        {
            await _userPost.Update(id, user);
        }

        public async Task<IEnumerable<Post>> GetPostbyuser(string uname)
        {
            return await _userPost.GetPostbyuser(uname);
        }
        public async Task<UserPost> AddUserPost(int userid, int postid, bool isauthor)
        {
            return await _userPost.AddUserPosts(userid, postid, isauthor);
        }
        public async Task<Post> Addpostwthuser(Post post, string username)
        {
            return await _userPost.Addpostwithuser(post, username);
        }
        public async Task<IEnumerable<Post>> GetPosttitle(string title)
        {
            return await _userPost.GetPostbyTitle(title);
        }
    }
}
