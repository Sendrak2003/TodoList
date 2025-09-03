using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Common.Interfaces;

namespace Todo.Application.Todos.Commands
{
    /// <summary>
    /// Команда удаления задачи по идентификатору.
    /// </summary>
    public record DeleteTodoCommand(int Id) : IRequest<bool>;

    /// <summary>
    /// Обработчик команды <see cref="DeleteTodoCommand"/>.
    /// </summary>
    public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand, bool>
    {
        private readonly IApplicationDbContext _dbContext;

        public DeleteTodoCommandHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task<bool> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.TodoItems.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null)
            {
                return false;
            }

            _dbContext.TodoItems.Remove(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}


