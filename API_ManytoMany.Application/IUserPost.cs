namespace API_ManytoMany.Application
{
    public interface IUserPost<TEntity,TKey> where TEntity :class where TKey:notnull,IEquatable<int>
    {
        Task<IEnumerable<TEntity>> GetAll();
        Task<TEntity> GetById(TKey id);
        Task<TEntity> Add(TEntity entity);
        Task Update(TKey id, TEntity entity);

    }
}
