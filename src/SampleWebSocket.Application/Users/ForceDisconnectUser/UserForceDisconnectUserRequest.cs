using MediatR;

namespace SampleWebSocket.Application.Users.ForceDisconnectUser;
public record UserForceDisconnectUserRequest(
	string UserId) : IRequest;
