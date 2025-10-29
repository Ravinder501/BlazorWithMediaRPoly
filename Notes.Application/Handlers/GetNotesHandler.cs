using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.DTOs;
using Notes.Application.Queries;
using Notes.Domain.Abstractions;
using Notes.Domain.Entities;
using Polly;
using Polly.Registry;

namespace Notes.Application.Handlers
{
    public class GetNotesHandler : IRequestHandler<GetNotesQuery, IEnumerable<NoteDto>>
    {
        INoteRepository _repository;
        IMapper _mapper;
        IAsyncPolicy _asyncPolicy;
        public GetNotesHandler(INoteRepository repository, IMapper mapper, IReadOnlyPolicyRegistry<string> registry)
        {
            _repository = repository;
            _mapper = mapper;
            _asyncPolicy = registry.Get<IAsyncPolicy>("Timeout");
        }
        public async Task<IEnumerable<NoteDto>> Handle(GetNotesQuery request, CancellationToken cancellationToken)
        {
            List<Note>? notes = null;
            await _asyncPolicy.ExecuteAsync(async () =>
             {
                 notes = await _repository.Query().OrderByDescending(n => n.CreatedDate).ToListAsync();
             });
            return _mapper.Map<IEnumerable<NoteDto>>(notes);

        }
    }
}
