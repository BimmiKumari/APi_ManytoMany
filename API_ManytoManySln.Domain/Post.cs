using API_ManytoMany.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManytoManySln.Domain
{
    public class Post
    {
        public int? Postid { get; set; }
        public string? PostTitle { get; set; }
        public string Content { get; set; }
        public DateTime PostedOn { get; set; } = DateTime.Now;

        public ICollection<UserPost>? UserPosts { get; set; }

    }
}
