using AutoMapper;
using MediatR;
using Notes.Application.Commands;
using Notes.Application.DTOs;
using Notes.Domain.Abstractions;
using Polly;
using Polly.Registry;

namespace Notes.Application.Handlers
{
    public class UpdateNoteHandler : IRequestHandler<UpdateNoteCommand>
    {
        INoteRepository _repository;
        IMapper _mapper;
        IAsyncPolicy _asyncPolicy;

        public UpdateNoteHandler(INoteRepository noteRepository, IMapper mapper, IReadOnlyPolicyRegistry<string> registry)
        {
            _repository = noteRepository;
            _mapper = mapper;
            _asyncPolicy = registry.Get<IAsyncPolicy>("CircuitBreaker");
        }
        public async Task Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
        {
            await _asyncPolicy.ExecuteAsync(async () =>
            {
                await Update(request.noteDto, cancellationToken);
            });
        }

        private async Task Update(NoteDto noteDto, CancellationToken cancellationToken)
        {
            var note = await _repository.GetAsync(noteDto.Id, cancellationToken) ?? throw new KeyNotFoundException("Note not found");
            _mapper.Map(noteDto, note);
            note.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(note, cancellationToken);
        }
    }
}
