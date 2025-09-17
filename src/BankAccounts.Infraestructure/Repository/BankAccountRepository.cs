using BankAccounts.Commons.Dtos;
using BankAccounts.Infraestructure.Entities;
using BankAccounts.Infraestructure.Interfaces;
using Mapster;
using System.Text.Json;

namespace BankAccounts.Infraestructure.Repository;
public class BankAccountRepository : IBankAccountRepository
{

    /// <summary>
    /// 
    /// </summary>
    public BankAccountRepository()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<IReadOnlyList<BankAccountDto>> GetAll(string path)
    {
        List<BankAccount> result = new DirectoryInfo(path)
            .GetFiles("*")
            .Select(file =>
            {
                string json = File.ReadAllText(file.FullName);
                BankAccount data = JsonSerializer.Deserialize<BankAccount>(json) ?? new();
                return data;
            })
            .Where(x => x is not null)
            .Where(x => !string.IsNullOrEmpty(x.AccountNumber))
            .ToList() ?? [];
        List<BankAccountDto> mapResult = result.Adapt<List<BankAccountDto>>();
        return mapResult.AsReadOnly();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bankAccount"></param>
    /// <param name="path"></param>
    /// <returns></returns>
    public async Task<BankAccountDto> CreateNew(BankAccountDto bankAccount, string path)
    {
        BankAccount toInsert = bankAccount.Adapt<BankAccount>();
        string content = JsonSerializer.Serialize(bankAccount);
        File.WriteAllText(path, content);
        return toInsert.Adapt<BankAccountDto>();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public async Task Delete(string path)
    {
        File.Delete(path);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bankAccount"></param>
    /// <param name="path"></param>
    /// <returns></returns>
    /// <exception cref="FileNotFoundException"></exception>
    public async Task<BankAccountDto> UpdateBalance(BankAccountDto bankAccount, string path)
    {
        BankAccount toUpdate = bankAccount.Adapt<BankAccount>();
        string content = JsonSerializer.Serialize(bankAccount);

        await File.WriteAllTextAsync(path, content);

        return toUpdate.Adapt<BankAccountDto>();
    }

}
