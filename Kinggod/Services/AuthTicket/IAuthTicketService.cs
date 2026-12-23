/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Services.AuthTicket;

public interface IAuthTicketService
{
    Task<AuthTicketResult> CreateAuthTicketAsync(string accountId);
}