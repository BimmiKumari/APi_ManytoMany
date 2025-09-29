using API_ManytoManySln.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManytoMany.Domain
{
    public class UserPost
    {
        public int? UserId { get; set; }
        public User? User { get; set; }
        public int? PostId { get; set; }
        public Post? Post { get; set; }

        public bool isAuthor { get; set; }
    }
}
