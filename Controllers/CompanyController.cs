using Microsoft.AspNetCore.Mvc;
using WebAPI.Entities;
using WebAPI.Responses;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class CompanyController(ICompanyService companyService) : ControllerBase
{
    [HttpGet]
    public List<Company> GetCompanies()
    {
        return companyService.GetCompanies();
    }
    
    [HttpGet("{companyId:int}")]
    public Response<Company?> GetCompanyById(int companyId)
    {
        return companyService.GetCompanyById(companyId);
    }
    
    [HttpPost]
    public Response<string> Add(Company model)
    {
        return companyService.Add(model);
    }
    
    [HttpPut]
    public Response<string> Update(Company model)
    {
        return companyService.Update(model);
    }
    
    [HttpDelete("{companyId:int}")]
    public Response<string> Delete(int companyId)
    {
        return companyService.Delete(companyId);
    }
}