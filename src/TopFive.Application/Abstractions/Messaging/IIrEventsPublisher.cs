using TopFive.Application.Messages;

namespace TopFive.Application.Abstractions.Messaging;


public interface IIrEventsPublisher
{
    Task PublishIrDedoDuroAsync(IrDedoDuroMessage msg, CancellationToken ct = default);
}