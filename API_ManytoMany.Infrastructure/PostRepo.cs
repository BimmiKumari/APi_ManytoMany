using API_ManytoMany.Application;
using API_ManytoManySln.Data;
using API_ManytoManySln.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManytoMany.Infrastructure
{
    public class PostRepo: IUserPost<Post, int>
    {
        private readonly UserPostContext _cont;
        public PostRepo(UserPostContext cont)
        {
            _cont = cont;
        }

        public async Task<IEnumerable<Post>> GetAll()
        {
            return await _cont.Posts.Include(a => a.UserPosts).ThenInclude(u => u.User).ToListAsync();
        }

        public async Task<Post> GetById(int id)
        {

            return await _cont.Posts.FirstOrDefaultAsync(x => x.Postid == id) ?? throw new KeyNotFoundException("Userid not Found");
        }

        public async Task<Post> Add(Post Entity)
        {
            await _cont.Posts.AddAsync(Entity);
            await _cont.SaveChangesAsync();
            return Entity;
        }

        public async Task Update(int id, Post Entity)
        {
            if (id != Entity.Postid)
            {
                throw new KeyNotFoundException("Record not found");
            }
            _cont.Posts.Update(Entity);
            await _cont.SaveChangesAsync();
        }
        

      
    }
}
