
namespace BankAccounts.Commons.Dtos;
public class BankAccountDto
{
    /// <summary>
    /// autoincremental
    /// </summary>
    public int? Id { get; set; }
    /// <summary>
    /// Número de cuenta
    /// </summary>
    public string? AccountNumber { get; set; } = string.Empty;
    /// <summary>
    /// Nombre del dueño de la cuenta
    /// </summary>
    public string? OwnerName { get; set; } = string.Empty;
    /// <summary>
    /// Total 
    /// </summary>
    public decimal? Balance { get; set; } = decimal.MinValue;
    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime? CreatedAt { get; set; } = DateTime.Now;
}

