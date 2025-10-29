using MediatR;

namespace Notes.Application.Commands
{
    public record DeleteNoteCommand(int id) : IRequest;
}
