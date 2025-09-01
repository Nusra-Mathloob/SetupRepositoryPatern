using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts.Persistence
{
    public interface IRepository<T> where T : class
    {
        //CRUD Methods

        void Add(T entity);

        void Update(T entity);

        void AddRange(IEnumerable<T> entities);

        void remove(T entity);

        void RemoveRange(IEnumerable<T> entities);

        T Get(int id);

        IEnumerable<T> GetAll();    
        IEnumerable<T> Find (Expression<Func<T, bool>> predicate);      


    }
}
