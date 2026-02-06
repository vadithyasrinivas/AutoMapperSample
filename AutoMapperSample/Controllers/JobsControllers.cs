using AutoMapperSample.DTO;
using AutoMapperSample.ServiceLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AutoMapperSample.Models;
namespace AutoMapperSample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsControllers : ControllerBase
    {
        private readonly IJobService _jobService;
        private JobDTO dto;

        public JobsControllers(IJobService jobService)
        {
            _jobService = jobService;
        }
        [HttpGet("GetAllJob")]
        public List<Job> GetAll()
        {
            return _jobService.GetJobAll();
        }
        [HttpGet("GetJob")]
        public async Task<JobDTO> GetJob()
        {

            var x = await _jobService.GetJob();
            return x;
        }
        [HttpPost]
        public void Post(JobDTO dto)
        {
            _jobService.AddJobDTO(dto);
        }
        [HttpPut]
        public void Put(JobDTO dto)
        {
            _jobService.UpdateJobDTO(dto);
        }
        [HttpDelete]
        public void Remove(int id)
        {
            _jobService.Delete(id);
        }
    }
}
