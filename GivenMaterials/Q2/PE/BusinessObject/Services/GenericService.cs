using BusinessObject.IServices;
using DataAccess.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Services
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IGenericRepository<T> _repository;

        public GenericService(IGenericRepository<T> repository)
        {
            _repository = repository;
        }

        public List<T> GetAll()
        {
            return _repository.GetAll();
        }

        public T? GetById(object id)
        {
            return _repository.GetById(id);
        }

        public void Add(T entity)
        {
            _repository.Add(entity);
        }

        public void Update(T entity)
        {
            _repository.Update(entity);
        }

        public void Delete(T entity)
        {
            _repository.Delete(entity);
        }

        public void Delete(object id)
        {
            _repository.Delete(id);
        }

        public List<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _repository.Find(predicate);
        }
    }
}
