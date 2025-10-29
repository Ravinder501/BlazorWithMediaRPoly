using AutoMapper;
using MediatR;
using Notes.Application.Commands;
using Notes.Domain.Abstractions;
using Notes.Domain.Entities;
using Polly;
using Polly.Registry;

namespace Notes.Application.Handlers
{
    public class CreateNoteHandler
    {
        public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand>
        {
            INoteRepository _repository;
            IMapper _mapper;
            IAsyncPolicy _asyncPolicy;
            public CreateNoteCommandHandler(INoteRepository noteRepository, IMapper mapper, IReadOnlyPolicyRegistry<string> registry)
            {
                _repository = noteRepository;
                _mapper = mapper;
                var retry = registry.Get<IAsyncPolicy>("Retry");
                var timeout = registry.Get<IAsyncPolicy>("Timeout");
                _asyncPolicy = Policy.WrapAsync(retry, timeout);
            }

            public async Task Handle(CreateNoteCommand request, CancellationToken cancellationToken)
            {
                var note = _mapper.Map<Note>(request.noteDto);
                await _asyncPolicy.ExecuteAsync(async () =>
                {
                    await _repository.AddAsync(note, cancellationToken);
                });
            }
        }
    }
}
