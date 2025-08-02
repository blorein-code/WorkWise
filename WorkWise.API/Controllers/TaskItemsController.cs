using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WorkWise.Application.Services.Interfaces;
using WorkWise.Domain.Entities;

namespace WorkWise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskItemsController : ControllerBase
    {
        private readonly ITaskItemService _taskItemService;
        public TaskItemsController(ITaskItemService taskItemService)
        {
            _taskItemService = taskItemService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskItemService.GetAllAsync();
            return Ok(tasks);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var task = await _taskItemService.GetByIdAsync(id);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            await _taskItemService.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new {id = task.Id}, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, TaskItem item)
        {
            if (id != item.Id)
                return BadRequest();
            await _taskItemService.UpdateAsync(item);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(Guid id)
        {
            await _taskItemService.DeleteAsync(id);
            return NoContent();
        }
    }
}
