using MediatR;
using Notes.Application.DTOs;

namespace Notes.Application.Queries
{
    public record GetNotesQuery : IRequest<IEnumerable<NoteDto>>;
}
