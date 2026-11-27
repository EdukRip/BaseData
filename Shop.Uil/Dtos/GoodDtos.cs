using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Модель товара для отображения клиенту (Response DTO)
/// </summary>
public record GoodResponseDto(
    /// <example>1</example>
    int Id,
    /// <example>Жвачка</example>
    string Name,
    /// <example>GD-001</example>
    string Code
);

/// <summary>
/// Модель для создания или обновления товара (Request DTO)
/// </summary>
public class GoodUpsertDto
{
    /// <summary>
    /// Название товара (минимум 1 символ)
    /// </summary>
    /// <example>Хлеб</example>
    [Required(ErrorMessage = "Название товара обязательно")]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный код товара (минимум 1 символ)
    /// </summary>
    /// <example>GD-001</example>
    [Required(ErrorMessage = "Код товара обязателен")]
    [MinLength(1)]
    public string Code { get; set; } = string.Empty;
}