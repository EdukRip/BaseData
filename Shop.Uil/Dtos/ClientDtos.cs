using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Модель клиента для отображения клиенту (Response DTO)
/// </summary>
public record ClientResponseDto(
    /// <example>1</example>
    int Id,
    /// <example>Пётр</example>
    string FirstName,
    /// <example>Петров</example>
    string LastName,
    /// <example>Петрович</example>
    string? Patronymic,
    /// <example>2007-01-04</example>
    DateTime Birthday
);

/// <summary>
/// Модель для создания или обновления клиента (Request DTO)
/// </summary>
public class ClientUpsertDto
{
    /// <summary>
    /// Имя клиента (минимум 2 символа)
    /// </summary>
    /// <example>Иван</example>
    [Required(ErrorMessage = "Имя клиента обязательна")]
    [MinLength(2)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Имя клиента (минимум 2 символа)
    /// </summary>
    /// <example>Иванов</example>
    [Required(ErrorMessage = "Фамилия клиента обязательна")]
    [MinLength(2)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Отчество (Необязательно)
    /// </summary>
    /// <example>Иванович</example>
    public string? Patronymic { get; set; } = string.Empty;

    /// <summary>
    /// Дата рождения
    /// </summary>
    /// <example>2000-01-04</example>
    [Required(ErrorMessage = "Дата рождения обязательна")]
    public DateTime Birthday { get; set; }
}
