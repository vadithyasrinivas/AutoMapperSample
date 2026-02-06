using AutoMapperSample.DTO;
using AutoMapperSample.Models;
namespace AutoMapperSample.ServiceLayer
{
    public interface IJobService
    {
        public List<Job> GetJobAll();
        public void UpdateJobDTO(JobDTO dto);
        public Task<JobDTO> GetJob();
        public void Delete(int id);
        public void AddJobDTO(JobDTO dto);

    }
}
