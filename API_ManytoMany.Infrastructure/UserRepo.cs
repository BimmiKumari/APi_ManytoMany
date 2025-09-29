using API_ManytoMany.Application;
using API_ManytoMany.Domain;
using API_ManytoManySln.Data;
using API_ManytoManySln.Domain;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace API_ManytoMany.Infrastructure
{
    public class UserRepo: IUserPost<User,int>
    {
        private readonly UserPostContext _cont;
        public UserRepo(UserPostContext cont)
        {
            _cont = cont;
        }
        public async Task<IEnumerable<User>> GetAll()
        {
            return await _cont.Users.Include(a=>a.UserPosts).ThenInclude(u=>u.Post).ToListAsync();

        }

        public async Task<User> GetById(int id)
        {
            return await _cont.Users.FirstOrDefaultAsync(x => x.UserID == id)?? throw new KeyNotFoundException("Userid not Found");
        }

        public async Task<User> Add(User Entity)
        {
            await _cont.Users.AddAsync(Entity);
            await _cont.SaveChangesAsync();
            return Entity;
        }

        public async Task Update(int id, User Entity)
        {
            if (id != Entity.UserID)
            {
                throw new KeyNotFoundException("Record not found");
            }
            var Exitinguser = await _cont.Users.FirstOrDefaultAsync(X => X.UserID == id);
            Exitinguser.UserName = Entity.UserName;
            Exitinguser.email = Entity.email;
            Exitinguser.createdAt= Entity.createdAt;
            _cont.Users.Update(Exitinguser);
            await _cont.SaveChangesAsync();
        }

        public async Task<IEnumerable<Post>> GetPostbyuser(string uname)
        {
            var query = from u in _cont.Users
                        where u.UserName == uname
                        join up in _cont.UserPosts on u.UserID equals up.UserId
                        join p in _cont.Posts on up.PostId equals p.Postid
                        select p;

            return await query.Include(p => p.UserPosts).ToListAsync();
        }

        public async Task<UserPost> AddUserPosts(int userid, int postid, bool isauthor)
        {
            var userExists = await _cont.Users.AnyAsync(u => u.UserID == userid);
            var postExists = await _cont.Posts.AnyAsync(p => p.Postid == postid);

            if (!userExists || !postExists)
                throw new KeyNotFoundException("User or Post not found");

            var existing = await _cont.UserPosts.FindAsync(userid, postid);
            if (existing is not null)
            {
                existing.isAuthor = isauthor;
                await _cont.SaveChangesAsync();
                return existing;
            }
            var link = new UserPost
            {
                UserId = userid,
                PostId = postid,
                isAuthor = isauthor
            };
            _cont.UserPosts.Add(link);
            await _cont.SaveChangesAsync();
            return link;
        }
        public async Task<IEnumerable<Post>> GetPostbyTitle(string title)
        {
            return await _cont.Posts.Where(x => x.PostTitle.ToLower().Contains(title.ToLower())).ToListAsync();
        }
        public async Task<Post> Addpostwithuser(Post post, string username)
        {
            User user = await _cont.Users.FirstOrDefaultAsync(u => u.UserName == username) ?? throw new KeyNotFoundException("Username doesnot exist");
            UserPost up = new UserPost()
            {
                UserId = user.UserID,
                PostId = post.Postid,
                isAuthor = true
            };
            _cont.Posts.Add(post);
            _cont.SaveChanges();
            return post;
        }
    }
}
