using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;

namespace Todo.Application.Todos.Queries
{
/// <summary>
    ///     Lightweight DTO for returning Todo items.
    /// </summary>
    public record TodoItemDto(int Id, string Title, bool IsCompleted);

    /// <summary>
    ///     Query to get all Todo items.
    /// </summary>
    public record GetTodosQuery() : IRequest<List<TodoItemDto>>;

    /// <summary>
    ///     Handles <see cref="GetTodosQuery"/> by reading from the database.
    /// </summary>
    public class GetTodosQueryHandler : IRequestHandler<GetTodosQuery, List<TodoItemDto>>
    {
        private readonly IApplicationDbContext _dbContext;

        /// <summary>
        ///     Initializes handler with <see cref="IApplicationDbContext"/>.
        /// </summary>
        public GetTodosQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task<List<TodoItemDto>> Handle(GetTodosQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.TodoItems
                .AsNoTracking()
                .Select(x => new TodoItemDto(x.Id, x.Title, x.IsCompleted))
                .ToListAsync(cancellationToken);
        }
    }
}

