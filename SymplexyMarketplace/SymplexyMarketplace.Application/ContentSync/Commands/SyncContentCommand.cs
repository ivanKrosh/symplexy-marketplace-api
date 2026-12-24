using MediatR;
using SymplexyMarketplace.Application.Platforms.Models;
using SymplexyMarketplace.Application.Ports;

namespace SymplexyMarketplace.Application.ContentSync.Commands;

public class SyncContentCommand : IRequest { }

public class SyncContentCommandHandler(
    IContentSynchronizer<SearchCategory> categorySynchronizer,
    IContentSynchronizer<SearchFunction> functionSynchronizer) : IRequestHandler<SyncContentCommand>
{
    public async Task Handle(SyncContentCommand command, CancellationToken cancellationToken)
    {
        await categorySynchronizer.Sync();
        await functionSynchronizer.Sync();
    }
}