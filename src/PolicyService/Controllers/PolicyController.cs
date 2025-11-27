using Microsoft.AspNetCore.Mvc;
using PolicyService.Models;

namespace PolicyService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolicyController : ControllerBase
{
    private static readonly List<Policy> _policies = new()
    {
        new Policy { Id = 1, PolicyNumber = "POL-001", CustomerId = 1, Type = "Auto", Amount = 500.00m, StartDate = DateTime.Now.AddDays(-30), EndDate = DateTime.Now.AddDays(335) },
        new Policy { Id = 2, PolicyNumber = "POL-002", CustomerId = 1, Type = "Home", Amount = 1200.00m, StartDate = DateTime.Now.AddDays(-100), EndDate = DateTime.Now.AddDays(265) },
        new Policy { Id = 3, PolicyNumber = "POL-003", CustomerId = 2, Type = "Health", Amount = 300.00m, StartDate = DateTime.Now.AddDays(-10), EndDate = DateTime.Now.AddDays(355) }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Policy>> Get()
    {
        return Ok(_policies);
    }

    [HttpGet("{id}")]
    public ActionResult<Policy> Get(int id)
    {
        var policy = _policies.FirstOrDefault(p => p.Id == id);
        if (policy == null)
        {
            return NotFound();
        }
        return Ok(policy);
    }

    [HttpGet("customer/{customerId}")]
    public ActionResult<IEnumerable<Policy>> GetByCustomer(int customerId)
    {
        var policies = _policies.Where(p => p.CustomerId == customerId).ToList();
        return Ok(policies);
    }

    [HttpPost]
    public ActionResult<Policy> Post([FromBody] Policy policy)
    {
        policy.Id = _policies.Max(p => p.Id) + 1;
        _policies.Add(policy);
        return CreatedAtAction(nameof(Get), new { id = policy.Id }, policy);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Policy policy)
    {
        var existingPolicy = _policies.FirstOrDefault(p => p.Id == id);
        if (existingPolicy == null)
        {
            return NotFound();
        }

        existingPolicy.PolicyNumber = policy.PolicyNumber;
        existingPolicy.CustomerId = policy.CustomerId;
        existingPolicy.Type = policy.Type;
        existingPolicy.Amount = policy.Amount;
        existingPolicy.StartDate = policy.StartDate;
        existingPolicy.EndDate = policy.EndDate;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var policy = _policies.FirstOrDefault(p => p.Id == id);
        if (policy == null)
        {
            return NotFound();
        }

        _policies.Remove(policy);
        return NoContent();
    }
}
