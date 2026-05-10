using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoGameAPI.Models.DTOs;
using VideoGameAPI.Services;

namespace VideoGameAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublishersController : ControllerBase
{
    private readonly PublisherService _publisherService;
    
    public PublishersController(PublisherService publisherService)
    {
        _publisherService = publisherService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var publishers = await _publisherService.GetAllAsync();
        return Ok(publishers);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var publisher = await _publisherService.GetByIdAsync(id);
        if (publisher == null) return NotFound();
        return Ok(publisher);
    }
    
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreatePublisherDto dto)
    {
        var publisher = await _publisherService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = publisher.Id }, publisher);
    }
    
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePublisherDto dto)
    {
        var result = await _publisherService.UpdateAsync(id, dto);
        if (!result) return NotFound();
        return NoContent();
    }
    
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // This will set NULL in GamePublisher.PublisherId
        var result = await _publisherService.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}