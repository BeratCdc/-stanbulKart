using Dapper.Contrib.Extensions;
using DataAccessLayer.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperGenericRepository<T> : IGenericDal<T> where T : class
    {
        public readonly DbConnectionFactory _connectionFactory;

        public DapperGenericRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public void Delete(T t)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Delete(t);
        }

        public List<T> GetAll()
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.GetAll<T>().ToList();

        }

        public T GetById(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.Get<T>(id);
        }

        public void Insert(T t)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Insert(t);
        }

        public void Update(T t)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Update(t);
        }
    }
}
