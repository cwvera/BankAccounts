using BankAccounts.Commons.Dtos;
using BankAccounts.Infraestructure.Interfaces;
using BankAccounts.Services.Interfaces;
using BankAccounts.Services.Validators;
using FluentValidation.Results;
using Microsoft.Extensions.Hosting;

namespace BankAccounts.Services.Services;
public class BankAccountService : IBankAccount
{
    private readonly IBankAccountRepository _repository;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    private readonly string _basePath = string.Empty;

    public BankAccountService(IBankAccountRepository repository, IHostEnvironment env)
    {
        _repository = repository;
        string root = env.ContentRootPath;
        string basePath = Path.Combine(root, "Data\\Accounts");
        if (!Directory.Exists(basePath)) Directory.CreateDirectory(basePath);
        _basePath = basePath;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<IReadOnlyList<BankAccountDto>> GetAll()
    {
        return await _repository.GetAll(_basePath);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<BankAccountDto?> GetById(int id)
    {
        IReadOnlyList<BankAccountDto> all = await _repository.GetAll(_basePath);
        return all.FirstOrDefault(x => x.Id == id);
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="bankAccount"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public async Task<BankAccountDto> CreateNew(BankAccountDto bankAccount)
    {
        ValidationResult validatorResult = new BankAccountValidator().Validate(bankAccount);
        IEnumerable<string> error = validatorResult.Errors.Select(x => x.ErrorMessage);

        if (!validatorResult.IsValid)
            throw new Exception(string.Join(", ", error));

        string accountPath = Path.Combine(_basePath, $"account-{bankAccount.AccountNumber}.txt");

        await _semaphore.WaitAsync();
        try
        {
            if (File.Exists(accountPath))
                throw new Exception($"{accountPath} exist no accept duplicate");

            int max = Directory.GetFiles(_basePath, "*", SearchOption.AllDirectories).Count();
            bankAccount.Id = max > 0 ? max + 1 : 1;
            return await _repository.CreateNew(bankAccount, accountPath);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> Delete(int id)
    {
        await _semaphore.WaitAsync();
        try
        {
            BankAccountDto? account = await GetById(id);
            if (account is null)
                throw new Exception($"Account with Id {id} does not exist");

            string accountPath = Path.Combine(_basePath, $"account-{account.AccountNumber}.txt");

            await _repository.Delete(accountPath);

            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="FileNotFoundException"></exception>
    public async Task<BankAccountDto> Deposit(int id, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        await _semaphore.WaitAsync();
        try
        {
            var account = await GetById(id);
            if (account is null)
                throw new FileNotFoundException($"Account with Id {id} does not exist");

            account.Balance += amount;
            string path = Path.Combine(_basePath, $"account-{account.AccountNumber}.txt");
            return await _repository.UpdateBalance(account, path);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="FileNotFoundException"></exception>
    /// <exception cref="UnauthorizedAccessException"></exception>
    public async Task<BankAccountDto> Withdraw(int id, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        await _semaphore.WaitAsync();
        try
        {
            var account = await GetById(id);
            if (account is null)
                throw new FileNotFoundException($"Account with Id {id} does not exist");

            if (account.Balance <= 0)
                throw new UnauthorizedAccessException("Account has no available balance.");

            if (account.Balance < amount)
                throw new UnauthorizedAccessException("Insufficient funds.");

            account.Balance -= amount;

            string path = Path.Combine(_basePath, $"account-{account.AccountNumber}.txt");
            return await _repository.UpdateBalance(account, path);
        }
        finally
        {
            _semaphore.Release();
        }
    }


}
