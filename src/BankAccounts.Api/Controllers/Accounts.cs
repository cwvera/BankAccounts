using BankAccounts.Commons.Dtos;
using BankAccounts.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace BankAccounts.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class Accounts : ControllerBase
{
    private readonly IBankAccount _bankAccount;
    public Accounts(IBankAccount bankAccount)
    {
        _bankAccount = bankAccount;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        IReadOnlyList<BankAccountDto> accounts = await _bankAccount.GetAll();
        return Ok(accounts);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        BankAccountDto? account = await _bankAccount.GetById(id);
        if (account is null)
            return NotFound($"Account with Id {id} was not found");

        return Ok(account);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bankAccount"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateNew([FromBody] BankAccountDto bankAccount)
    {
        var inserted = await _bankAccount.CreateNew(bankAccount);
        return Ok(inserted);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _bankAccount.Delete(id);
        return Ok($"Account with Id {id} was deleted successfully");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="body"></param>
    /// <returns></returns>
    [HttpPost("{id:int}/deposit")]
    public async Task<IActionResult> Deposit(int id, [FromBody] AmountDto body)
    {
        BankAccountDto updated = await _bankAccount.Deposit(id, body?.Amount ?? 0);
        return Ok(updated);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="body"></param>
    /// <returns></returns>
    [HttpPost("{id:int}/withdraw")]
    public async Task<IActionResult> Withdraw(int id, [FromBody] AmountDto body)
    {
        BankAccountDto updated = await _bankAccount.Withdraw(id, body?.Amount ?? 0);
        return Ok(updated);
    }
}
