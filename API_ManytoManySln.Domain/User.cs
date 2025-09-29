using API_ManytoMany.Domain;

namespace API_ManytoManySln.Domain
{
    public class User
    {
        public int? UserID { get; set; }
        public string UserName { get; set; }
        public string email { get; set; }
        public DateTime createdAt { get; set; } = DateTime.Now;
        public ICollection<UserPost>? UserPosts { get; set; }

    }
}
