using Microsoft.AspNetCore.Mvc;
using ClaimsService.Models;

namespace ClaimsService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private static readonly List<Claim> _claims = new()
    {
        new Claim { Id = 1, ClaimNumber = "CLM-001", PolicyId = 1, IncidentDate = DateTime.Now.AddDays(-5), Description = "Fender bender", Amount = 500.00m, Status = "Submitted" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Claim>> Get()
    {
        return Ok(_claims);
    }

    [HttpGet("{id}")]
    public ActionResult<Claim> Get(int id)
    {
        var claim = _claims.FirstOrDefault(c => c.Id == id);
        if (claim == null)
        {
            return NotFound();
        }
        return Ok(claim);
    }

    [HttpGet("policy/{policyId}")]
    public ActionResult<IEnumerable<Claim>> GetByPolicy(int policyId)
    {
        var claims = _claims.Where(c => c.PolicyId == policyId).ToList();
        return Ok(claims);
    }

    [HttpPost]
    public ActionResult<Claim> Post([FromBody] Claim claim)
    {
        claim.Id = _claims.Max(c => c.Id) + 1;
        _claims.Add(claim);
        return CreatedAtAction(nameof(Get), new { id = claim.Id }, claim);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Claim claim)
    {
        var existingClaim = _claims.FirstOrDefault(c => c.Id == id);
        if (existingClaim == null)
        {
            return NotFound();
        }

        existingClaim.ClaimNumber = claim.ClaimNumber;
        existingClaim.PolicyId = claim.PolicyId;
        existingClaim.IncidentDate = claim.IncidentDate;
        existingClaim.Description = claim.Description;
        existingClaim.Amount = claim.Amount;
        existingClaim.Status = claim.Status;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var claim = _claims.FirstOrDefault(c => c.Id == id);
        if (claim == null)
        {
            return NotFound();
        }

        _claims.Remove(claim);
        return NoContent();
    }
}
