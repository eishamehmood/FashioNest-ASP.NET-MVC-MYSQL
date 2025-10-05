using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases
{
    public class EntityService<TEntity> where TEntity : class
    {
        private readonly IRepository<TEntity> _repository;

        // Constructor Injection for Dependency Injection
        public EntityService(IRepository<TEntity> repository)
        {
            _repository = repository;
        }

        // Add Use Case
        public void Add(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            _repository.Add(entity);
        }

        // Update Use Case
        public void Update(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            _repository.Update(entity);
        }

        // Get All Use Case
        public List<TEntity> Get_All()
        {
            return _repository.Get_All();
        }

        // Get By ID Use Case
        public TEntity GetById(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("Id cannot be null or empty.", nameof(id));

            return _repository.GetBy_ID(id);
        }

        // Delete Use Case
        public void Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("Id cannot be null or empty.", nameof(id));

            _repository.Delete(id);
        }

        // Entity Exists Use Case
        public bool EntityExists(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("Id cannot be null or empty.", nameof(id));

            return _repository.EntityExists(id);
        }
    }
}
