namespace Despensa360.Application.Abstractions.Messaging;

public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    Task Handle(TCommand request, CancellationToken cancellationToken = default);
}

public interface ICommandHandler<in TCommand, TResult>
 where TCommand : ICommand<TResult>
{
    Task<TResult> Handle(TCommand request, CancellationToken cancellationToken = default);
}
