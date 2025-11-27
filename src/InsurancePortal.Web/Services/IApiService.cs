using InsurancePortal.Web.Models;

namespace InsurancePortal.Web.Services;

public interface IApiService
{
    // Customer Methods
    Task<List<Customer>> GetCustomersAsync();
    Task<Customer?> GetCustomerAsync(int id);
    Task<Customer?> CreateCustomerAsync(Customer customer);
    Task UpdateCustomerAsync(int id, Customer customer);
    Task DeleteCustomerAsync(int id);

    // Policy Methods
    Task<List<Policy>> GetPoliciesAsync();
    Task<Policy?> GetPolicyAsync(int id);
    Task<List<Policy>> GetPoliciesByCustomerAsync(int customerId);
    Task<Policy?> CreatePolicyAsync(Policy policy);
    Task UpdatePolicyAsync(int id, Policy policy);
    Task DeletePolicyAsync(int id);

    // Claim Methods
    Task<List<Claim>> GetClaimsAsync();
    Task<Claim?> GetClaimAsync(int id);
    Task<List<Claim>> GetClaimsByPolicyAsync(int policyId);
    Task<Claim?> CreateClaimAsync(Claim claim);
    Task UpdateClaimAsync(int id, Claim claim);
    Task DeleteClaimAsync(int id);
}
