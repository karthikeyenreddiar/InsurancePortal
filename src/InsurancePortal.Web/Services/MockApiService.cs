using InsurancePortal.Web.Models;

namespace InsurancePortal.Web.Services;

public class MockApiService : IApiService
{
    private readonly List<Customer> _customers;
    private readonly List<Policy> _policies;
    private readonly List<Claim> _claims;
    private int _nextCustomerId = 3;
    private int _nextPolicyId = 4;
    private int _nextClaimId = 2;

    public MockApiService()
    {
        // Initialize mock data
        _customers = new List<Customer>
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", PhoneNumber = "555-1234", Address = "123 Main St, Springfield" },
            new Customer { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", PhoneNumber = "555-5678", Address = "456 Oak Ave, Riverside" }
        };

        _policies = new List<Policy>
        {
            new Policy { Id = 1, PolicyNumber = "POL-001", CustomerId = 1, Type = "Auto", Amount = 500.00m, StartDate = DateTime.Now.AddDays(-30), EndDate = DateTime.Now.AddDays(335) },
            new Policy { Id = 2, PolicyNumber = "POL-002", CustomerId = 1, Type = "Home", Amount = 1200.00m, StartDate = DateTime.Now.AddDays(-100), EndDate = DateTime.Now.AddDays(265) },
            new Policy { Id = 3, PolicyNumber = "POL-003", CustomerId = 2, Type = "Health", Amount = 300.00m, StartDate = DateTime.Now.AddDays(-10), EndDate = DateTime.Now.AddDays(355) }
        };

        _claims = new List<Claim>
        {
            new Claim { Id = 1, ClaimNumber = "CLM-001", PolicyId = 1, IncidentDate = DateTime.Now.AddDays(-5), Description = "Fender bender in parking lot", Amount = 500.00m, Status = "Submitted" }
        };
    }

    // Simulate network delay
    private async Task SimulateDelay()
    {
        await Task.Delay(300); // 300ms delay to simulate network latency
    }

    // Customer Methods
    public async Task<List<Customer>> GetCustomersAsync()
    {
        await SimulateDelay();
        return new List<Customer>(_customers);
    }

    public async Task<Customer?> GetCustomerAsync(int id)
    {
        await SimulateDelay();
        return _customers.FirstOrDefault(c => c.Id == id);
    }

    public async Task<Customer?> CreateCustomerAsync(Customer customer)
    {
        await SimulateDelay();
        customer.Id = _nextCustomerId++;
        _customers.Add(customer);
        return customer;
    }

    public async Task UpdateCustomerAsync(int id, Customer customer)
    {
        await SimulateDelay();
        var existingCustomer = _customers.FirstOrDefault(c => c.Id == id);
        if (existingCustomer != null)
        {
            existingCustomer.FirstName = customer.FirstName;
            existingCustomer.LastName = customer.LastName;
            existingCustomer.Email = customer.Email;
            existingCustomer.PhoneNumber = customer.PhoneNumber;
            existingCustomer.Address = customer.Address;
        }
    }

    public async Task DeleteCustomerAsync(int id)
    {
        await SimulateDelay();
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer != null)
        {
            _customers.Remove(customer);
        }
    }

    // Policy Methods
    public async Task<List<Policy>> GetPoliciesAsync()
    {
        await SimulateDelay();
        return new List<Policy>(_policies);
    }

    public async Task<Policy?> GetPolicyAsync(int id)
    {
        await SimulateDelay();
        return _policies.FirstOrDefault(p => p.Id == id);
    }

    public async Task<List<Policy>> GetPoliciesByCustomerAsync(int customerId)
    {
        await SimulateDelay();
        return _policies.Where(p => p.CustomerId == customerId).ToList();
    }

    public async Task<Policy?> CreatePolicyAsync(Policy policy)
    {
        await SimulateDelay();
        policy.Id = _nextPolicyId++;
        _policies.Add(policy);
        return policy;
    }

    public async Task UpdatePolicyAsync(int id, Policy policy)
    {
        await SimulateDelay();
        var existingPolicy = _policies.FirstOrDefault(p => p.Id == id);
        if (existingPolicy != null)
        {
            existingPolicy.PolicyNumber = policy.PolicyNumber;
            existingPolicy.CustomerId = policy.CustomerId;
            existingPolicy.Type = policy.Type;
            existingPolicy.Amount = policy.Amount;
            existingPolicy.StartDate = policy.StartDate;
            existingPolicy.EndDate = policy.EndDate;
        }
    }

    public async Task DeletePolicyAsync(int id)
    {
        await SimulateDelay();
        var policy = _policies.FirstOrDefault(p => p.Id == id);
        if (policy != null)
        {
            _policies.Remove(policy);
        }
    }

    // Claim Methods
    public async Task<List<Claim>> GetClaimsAsync()
    {
        await SimulateDelay();
        return new List<Claim>(_claims);
    }

    public async Task<Claim?> GetClaimAsync(int id)
    {
        await SimulateDelay();
        return _claims.FirstOrDefault(c => c.Id == id);
    }

    public async Task<List<Claim>> GetClaimsByPolicyAsync(int policyId)
    {
        await SimulateDelay();
        return _claims.Where(c => c.PolicyId == policyId).ToList();
    }

    public async Task<Claim?> CreateClaimAsync(Claim claim)
    {
        await SimulateDelay();
        claim.Id = _nextClaimId++;
        _claims.Add(claim);
        return claim;
    }

    public async Task UpdateClaimAsync(int id, Claim claim)
    {
        await SimulateDelay();
        var existingClaim = _claims.FirstOrDefault(c => c.Id == id);
        if (existingClaim != null)
        {
            existingClaim.ClaimNumber = claim.ClaimNumber;
            existingClaim.PolicyId = claim.PolicyId;
            existingClaim.IncidentDate = claim.IncidentDate;
            existingClaim.Description = claim.Description;
            existingClaim.Amount = claim.Amount;
            existingClaim.Status = claim.Status;
        }
    }

    public async Task DeleteClaimAsync(int id)
    {
        await SimulateDelay();
        var claim = _claims.FirstOrDefault(c => c.Id == id);
        if (claim != null)
        {
            _claims.Remove(claim);
        }
    }
}
