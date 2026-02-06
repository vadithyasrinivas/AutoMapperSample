using AutoMapper;
using AutoMapperSample.DTO;
using AutoMapperSample.RepositoryLayer;
using AutoMapperSample.Models;
namespace AutoMapperSample.ServiceLayer
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly IMapper _mapper;
        private object _jobService;

        public JobService(IJobRepository jobRepository, IMapper mapper)
        {
            _jobRepository = jobRepository;
            _mapper = mapper;
        }
        public List<Job> GetJobAll()
        {
            return _jobRepository.GetAllJob();
        }

        public async Task<JobDTO> GetJob()
        {
            var jobEntity = await _jobRepository.GetJob();
            var jobDTO = _mapper.Map<JobDTO>(jobEntity);
            return jobDTO;

        }

        public void AddJobDTO(JobDTO dto)
        {
            var jobEntity = _mapper.Map<Job>(dto);
            _jobRepository.CreateJob(dto);
        }
        public void UpdateJobDTO(JobDTO dto)
        {
            var jobEntity = _mapper.Map<Job>(dto);
            _jobRepository.UpdateJob(dto);
        }
        public void Delete(int id)
        {
            _jobRepository.DeleteJob(id);
        }


    }
}