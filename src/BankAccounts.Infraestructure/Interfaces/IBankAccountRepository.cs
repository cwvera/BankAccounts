using BankAccounts.Commons.Dtos;
using BankAccounts.Infraestructure.Entities;

namespace BankAccounts.Infraestructure.Interfaces;
public interface IBankAccountRepository
{
    Task<IReadOnlyList<BankAccountDto>> GetAll(string path);
    Task<BankAccountDto> CreateNew(BankAccountDto bankAccount, string path);
    Task Delete(string path);
    Task<BankAccountDto> UpdateBalance(BankAccountDto bankAccount, string path);
}
