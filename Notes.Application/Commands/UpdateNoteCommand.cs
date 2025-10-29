using MediatR;
using Notes.Application.DTOs;

namespace Notes.Application.Commands
{
    public record UpdateNoteCommand(NoteDto noteDto) : IRequest;
}
