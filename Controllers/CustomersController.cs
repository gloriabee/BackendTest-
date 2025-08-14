using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApp.Models;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly MyDbContext _context;
    public CustomersController(MyDbContext context)
    {
        _context = context;
    }


    // Get all customers data 
    // Get: api/customers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers() {
        var customers = await _context.Customers.ToListAsync();
        var count = customers.Count; 
        return customers;
    }


    // Get customer data by id
    // GET: api/customers/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
        {
            return NotFound();
        }
        return customer;
    }


    // GET with 3 parameters: make a request with 3 parameters

    [HttpGet("byfilter")]
    public async Task<ActionResult<IEnumerable<Customer>>> GetCustomerByParams(
        [FromQuery] string firstName,
        [FromQuery] string lastName,
        [FromQuery] string email
    )
    {
        var customers = await _context.Customers
        .Where(c =>
        c.FirstName == firstName &&
        c.LastName == lastName &&
        c.Email == email)
        .ToListAsync();

        if (customers == null || customers.Count == 0)
        {
            return NotFound("No customer found");
        }
        return Ok(customers);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> PostCustomer([FromBody] CustomerRequest request)
    {
        // checking at least 3 necessary fields
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
        string.IsNullOrWhiteSpace(request.Password) ||
        string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest("Firstname, password, and email are required");
        }

        var customer = new Customer
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone ?? "",
            Email = request.Email,
            Password = request.Password
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        var response = new CustomerResponse
        {
            CustomerId = customer.CustomerId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email
        };

        return Ok(response);

    }
}

public class CustomerRequest {
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
}

public class CustomerResponse
{
    public int CustomerId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
