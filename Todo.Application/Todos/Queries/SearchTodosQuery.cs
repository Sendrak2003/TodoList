using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;

namespace Todo.Application.Todos.Queries
{
    /// <summary>
    /// Поиск задач по ключевому слову в названии.
    /// </summary>
    public record SearchTodosQuery(string Keyword) : IRequest<List<TodoItemDto>>;

    /// <summary>
    /// Обработчик запроса <see cref="SearchTodosQuery"/>.
    /// </summary>
    public class SearchTodosQueryHandler : IRequestHandler<SearchTodosQuery, List<TodoItemDto>>
    {
        private readonly IApplicationDbContext _dbContext;

        public SearchTodosQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task<List<TodoItemDto>> Handle(SearchTodosQuery request, CancellationToken cancellationToken)
        {
            var keyword = request.Keyword?.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                return await _dbContext.TodoItems
                    .AsNoTracking()
                    .Select(x => new TodoItemDto(x.Id, x.Title, x.IsCompleted))
                    .ToListAsync(cancellationToken);
            }

            return await _dbContext.TodoItems
                .AsNoTracking()
                .Where(x => EF.Functions.Like(x.Title, "%" + keyword + "%"))
                .Select(x => new TodoItemDto(x.Id, x.Title, x.IsCompleted))
                .ToListAsync(cancellationToken);
        }
    }
}


