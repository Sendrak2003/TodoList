using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;

namespace Todo.Application.Todos.Commands
{
    /// <summary>
    /// Команда обновления задачи.
    /// </summary>
    public record UpdateTodoCommand(int Id, string Title, bool IsCompleted) : IRequest<bool>;

    /// <summary>
    /// Обработчик команды <see cref="UpdateTodoCommand"/>.
    /// </summary>
    public class UpdateTodoCommandHandler : IRequestHandler<UpdateTodoCommand, bool>
    {
        private readonly IApplicationDbContext _dbContext;

        public UpdateTodoCommandHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task<bool> Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.TodoItems.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null)
            {
                return false;
            }

            entity.Title = request.Title;
            if (entity.IsCompleted != request.IsCompleted)
            {
                entity.IsCompleted = request.IsCompleted;
                entity.CompletedAtUtc = request.IsCompleted ? DateTime.UtcNow : null;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}


