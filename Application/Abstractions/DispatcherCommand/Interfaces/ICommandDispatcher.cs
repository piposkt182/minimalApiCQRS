
namespace Application.Abstractions.DispatcherCommand.Interfaces
{
    public interface ICommandDispatcher
    {
        Task<TResult> SendAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : ICommand<TResult>;

        Task SendAsync<TCommand>(
           TCommand command,
           CancellationToken cancellationToken = default
       ) where TCommand : ICommand;
    }
}
