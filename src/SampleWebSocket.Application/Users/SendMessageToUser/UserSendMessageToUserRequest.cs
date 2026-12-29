using SampleWebSocket.Core.Users.Models;
using MediatR;

namespace SampleWebSocket.Application.Users.SendMessageToUser;
public record UserSendMessageToUserRequest(
	string UserId,
	UserMessageRisk Risk,
	string Message) : IRequest;
