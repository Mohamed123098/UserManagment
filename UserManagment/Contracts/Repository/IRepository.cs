namespace UserManagment.Contracts.Repository
{
    public interface IRepository<T>
    {
        // any thing in interface by dafult (abstract,public)
        void Create(T obj);
        T GetById(int id);
        List<T> GetAll(int page,int pageSize);
        void Upadte(T obj);
        void Delete(int id);
        void Save();


    }
}
