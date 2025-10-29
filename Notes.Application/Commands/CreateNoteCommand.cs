using MediatR;
using Notes.Application.DTOs;

namespace Notes.Application.Commands
{
    public record CreateNoteCommand(NoteDto noteDto) : IRequest;
}
