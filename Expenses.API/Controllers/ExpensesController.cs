using Expenses.API.Models;
using Expenses.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Expenses.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController:ControllerBase
{
    [HttpGet("GetAll")]
    public List<Expense> GetAll()
    {
        //todo: 
        return ExpensesService.GetAll();
    }
    
    [HttpGet("GetById/{id}")]
    public IActionResult GetByIdAll(int id)
    {
        var result = ExpensesService.GetById(id);
        if (result == null)
            return NotFound();

        return Ok(result);
    }
}