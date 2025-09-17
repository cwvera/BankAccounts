
using BankAccounts.Commons.Dtos;

namespace BankAccounts.Services.Interfaces;
public interface IBankAccount
{
    Task<IReadOnlyList<BankAccountDto>> GetAll();
    Task<BankAccountDto> CreateNew(BankAccountDto bankAccount);
    Task<BankAccountDto?> GetById(int id);
    Task<bool> Delete(int id);
    Task<BankAccountDto> Deposit(int id, decimal amount);
    Task<BankAccountDto> Withdraw(int id, decimal amount);
}
