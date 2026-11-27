using Microsoft.AspNetCore.Mvc;
using Shop.Bll;
using Shop.Bll.Services; // Предполагаемое пространство имен ваших сервисов BLL
using Shop.Uil.Dtos;

namespace Shop.Uil.Controllers;

/// <summary>
/// Управление клиентами торговой сети
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    /// <summary>
    /// Получить список всех клиентов
    /// </summary>
    /// <returns>Коллекция клиентов</returns>
    /// <response code="200">Список клиентов успешно получен</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ClientResponseDto>> GetAll()
    {
        var clients = _clientService.GetAll();
        var response = clients.Select(s => new ClientResponseDto(s.Id, s.FirstName, s.LastName, s.Patronymic, s.Birthday));
        return Ok(response);
    }

    /// <summary>
    /// Получить клиента по идентификатору
    /// </summary>
    /// <param name="id">Уникальный идентификатор клиента</param>
    /// <response code="200">Клиент найден</response>
    /// <response code="404">Клиент с указанным ID не найден</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClientResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ClientResponseDto> GetById(int id)
    {
        var client = _clientService.GetById(id);
        if (client is null)
            return NotFound($"Клиент с ID {id} не найден.");

        return Ok(new ClientResponseDto(client.Id, client.FirstName, client.LastName, client.Patronymic, client.Birthday));
    }

    /// <summary>
    /// Создать новый клиент
    /// </summary>
    /// <param name="dto">Данные нового клиента</param>
    /// <response code="201">Клиент успешно создан</response>
    /// <response code="400">Нарушены бизнес-правила (например, пустое имя или код)</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClientResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ClientResponseDto> Create([FromBody] ClientUpsertDto dto)
    {
        try
        {
            // Создаем сущность BLL (сработают проверки бизнес-логики из прошлой лабы)
            var clientBlo = new ClientBlo(dto.FirstName, dto.LastName, dto.Patronymic, dto.Birthday);
            var created = _clientService.Add(clientBlo);

            var response = new ClientResponseDto(created.Id, created.FirstName, created.LastName, created.Patronymic, created.Birthday);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Обновить данные существующего клиента
    /// </summary>
    /// <param name="id">Идентификатор обновляемого клиента</param>
    /// <param name="dto">Новые данные клиента</param>
    /// <response code="204">Данные успешно обновлены</response>
    /// <response code="400">Ошибка валидации бизнес-логики</response>
    /// <response code="404">Клиент не найден</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] ClientUpsertDto dto)
    {
        try
        {
            var existing = _clientService.GetById(id);
            if (existing is null)
                return NotFound();

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Patronymic = dto.Patronymic;
            existing.Birthday = dto.Birthday;
            _clientService.Update(existing);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Удалить Клиента
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <response code="204">Клиент успешно удален</response>
    /// <response code="404">Клиент не найден</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var deleted = _clientService.Delete(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
