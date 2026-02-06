using AutoMapperSample.Models;
using AutoMapperSample.ServiceLayer;
using AutoMapperSample.DTO;
namespace AutoMapperSample.RepositoryLayer
{
    public interface IJobRepository
    {
        public List<Job> GetAllJob();
       public  Task<Job> GetJob();
        void UpdateJob(JobDTO dto);
        public void DeleteJob(int id);
        public void CreateJob(JobDTO dto);
    }
}
