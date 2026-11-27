using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Модель магазина для отображения клиенту (Response DTO)
/// </summary>
public record ShopResponseDto(
    /// <example>1</example>
    int Id,
    /// <example>ТехноМир</example>
    string Name,
    /// <example>SHP-001</example>
    string Code
);

/// <summary>
/// Модель для создания или обновления магазина (Request DTO)
/// </summary>
public class ShopUpsertDto
{
    /// <summary>
    /// Название магазина (минимум 1 символ)
    /// </summary>
    /// <example>Продукты 24</example>
    [Required(ErrorMessage = "Название магазина обязательно")]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный код магазина (минимум 1 символ)
    /// </summary>
    /// <example>PRD-24</example>
    [Required(ErrorMessage = "Код магазина обязателен")]
    [MinLength(1)]
    public string Code { get; set; } = string.Empty;
}