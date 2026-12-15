using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.products;

public sealed class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, OperationResult<IReadOnlyList<string>>>
{
    private readonly FileStore _fileStore;

    public ListFilesQueryHandler(FileStore fileStore) { _fileStore = fileStore; }

    public async Task<OperationResult<IReadOnlyList<string>>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
    {
        if (request.ProductId <= 0)
        {
            return OperationResult<IReadOnlyList<string>>.Success(Array.Empty<string>());
        }

        var files = await _fileStore.ListFilesAsync(Path.Combine("Products", request.ProductId.ToString()), cancellationToken);
        var search = request.Search?.Trim();
        var extension = request.Extension?.Trim().TrimStart('.');
        var matches = files.Where(file =>
            (string.IsNullOrEmpty(search) || file.Contains(search, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(extension) || string.Equals(Path.GetExtension(file), "." + extension, StringComparison.OrdinalIgnoreCase)));
        return OperationResult<IReadOnlyList<string>>.Success(matches.ToList());
    }
}
