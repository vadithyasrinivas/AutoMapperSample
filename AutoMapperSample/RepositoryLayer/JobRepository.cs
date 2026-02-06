using AutoMapperSample.Models;
using AutoMapperSample.Data;
using AutoMapperSample.DTO;
namespace AutoMapperSample.RepositoryLayer
{
    public class JobRepository : IJobRepository
    {
        private readonly Appdbcontext _context;
        public JobRepository(Appdbcontext context)
        {
            _context = context;
        }
        public List<Job> GetAllJob()
        {
            return _context.Jobs.ToList();
        }
        public async Task<Job> GetJob()
        {
            return new Job
            {
                Id = 1,
                Title = "Software Developer",
                Status = "Open",
                CreatedOn = DateTime.UtcNow
            };
        }
        public void CreateJob(JobDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
            _context.Jobs.Add(new Job
            {
                Id = dto.Id,
                Title = dto.Title,
                Status = dto.Status,
                CreatedOn = DateTime.UtcNow
            });
            _context.SaveChanges();
        }
        public void UpdateJob(JobDTO dto)
        {
                if (dto == null)
                {
                    throw new ArgumentNullException(nameof(dto));
            }
                _context.Jobs.Update(new Job
                {
                    Id = dto.Id,
                    Title = dto.Title,
                    Status = dto.Status,
                    CreatedOn = DateTime.UtcNow
                });
            _context.SaveChanges();
            
        }
        public void DeleteJob(int id)
        {
                var job = _context.Jobs.Find(id);
            if (job == null)
            {
                throw new ArgumentException($"Job with ID {id} not found.");
            }
                _context.Jobs.Remove(job);
            _context.SaveChanges();
           
        }
    }
}
