
using API_ManytoManySln.Domain;
using API_ManytoMany.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManytoMany.Application
{
    public interface IUser
    {
        Task<IEnumerable<Post>> GetPostbyTitle(string title);
        Task<IEnumerable<Post>> GetPostbyuser(string uname);
        Task<Post> Addpostwithuser(Post post, string uname);
        Task<UserPost> AddUserPosts(int userid, int postid, bool isauthor);
    }
}
