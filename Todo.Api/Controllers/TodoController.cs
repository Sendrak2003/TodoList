
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Todo.Application.Todos.Commands;
using Todo.Application.Todos.Queries;

namespace Todo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    /// <summary>
    /// Работа с задачами Todo (создание, список, поиск, обновление, удаление).
    /// </summary>
    public class TodoController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Инициализация контроллера.
        /// </summary>
        public TodoController(IMediator mediator) => _mediator = mediator;

        /// <summary>
        /// Создать новую задачу.
        /// </summary>
        /// <param name="command">Данные новой задачи.</param>
        /// <returns>Идентификатор созданной задачи.</returns>
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<int>> Create([FromBody] CreateTodoCommand command) =>
            await _mediator.Send(command);

        /// <summary>
        /// Получить список всех задач.
        /// </summary>
        /// <returns>Список задач.</returns>
        [HttpGet]
        public async Task<ActionResult<List<TodoItemDto>>> Get() =>
            await _mediator.Send(new GetTodosQuery());

        /// <summary>
        /// Поиск задач по ключевому слову.
        /// </summary>
        /// <param name="q">Ключевое слово в названии.</param>
        /// <returns>Список найденных задач.</returns>
        [HttpGet("search")]
        public async Task<ActionResult<List<TodoItemDto>>> Search([FromQuery] string q) =>
            await _mediator.Send(new SearchTodosQuery(q));

        /// <summary>
        /// Обновить задачу.
        /// </summary>
        /// <param name="id">Идентификатор задачи из маршрута.</param>
        /// <param name="body">Новые значения.</param>
        /// <returns>NoContent если обновлено, NotFound если не найдено.</returns>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoCommand body)
        {
            if (id != body.Id) return BadRequest("Route id and body id mismatch");
            var ok = await _mediator.Send(body);
            return ok ? NoContent() : NotFound();
        }

        /// <summary>
        /// Удалить задачу по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор задачи.</param>
        /// <returns>NoContent если удалено, NotFound если не найдено.</returns>
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _mediator.Send(new DeleteTodoCommand(id));
            return ok ? NoContent() : NotFound();
        }
    }
}
