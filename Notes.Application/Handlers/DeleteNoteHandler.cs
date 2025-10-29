using MediatR;
using Notes.Application.Commands;
using Notes.Domain.Abstractions;
using Polly;
using Polly.Registry;

namespace Notes.Application.Handlers
{
    public class DeleteNoteHandler : IRequestHandler<DeleteNoteCommand>
    {
        INoteRepository _repository;
        IAsyncPolicy _policy;
        public DeleteNoteHandler(INoteRepository noteRepository, IReadOnlyPolicyRegistry<string> registry)
        {
            _repository = noteRepository;
            _policy = registry.Get<IAsyncPolicy>("Fallback");
        }

        public async Task Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
        {
            await _policy.ExecuteAsync(async () =>
             {
                 await _repository.DeleteAsync(request.id);
             });
        }
    }
}
