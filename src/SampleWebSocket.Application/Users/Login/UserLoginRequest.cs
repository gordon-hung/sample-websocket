using MediatR;

namespace SampleWebSocket.Application.Users.Login;
public record UserLoginRequest(
	string Account,
	string Password) : IRequest<UserLoginResponse>;
