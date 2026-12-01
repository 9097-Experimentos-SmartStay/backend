using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using BackendAwSmartstay.API.IAM.Application.Internal.CommandServices;
using BackendAwSmartstay.API.IAM.Domain.Model.Aggregates;
using BackendAwSmartstay.API.IAM.Domain.Repositories;
using BackendAwSmartstay.API.IAM.Interfaces.Authorization;
using BackendAwSmartstay.API.IAM.Interfaces.REST;
using BackendAwSmartstay.API.Shared.Domain.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace BackendAwSmartstay.API.Tests.IAM.Interfaces.REST;

[TestFixture]
public class UserAvatarControllerTests
{
    private sealed class EmptyAvatarRepository : IUserAvatarRepository
    {
        public Task AddAsync(UserAvatar entity) => Task.CompletedTask;
        public Task<UserAvatar?> FindByIdAsync(int id) => Task.FromResult<UserAvatar?>(null);
        public void Update(UserAvatar entity) { }
        public void Remove(UserAvatar entity) { }
        public Task<IEnumerable<UserAvatar>> ListAsync() => Task.FromResult<IEnumerable<UserAvatar>>([]);
    }

    private sealed class NoOpUnitOfWork : IUnitOfWork
    {
        public Task CompleteAsync() => Task.CompletedTask;
        public Task ExecuteInTransactionAsync(Func<Task> work) => work();
    }

    private static UserAvatarController SignedInController(int userId)
    {
        var service = new UserAvatarCommandService(new EmptyAvatarRepository(), new NoOpUnitOfWork(), TimeProvider.System);
        var identity = new ClaimsIdentity([new Claim(IamClaimTypes.UserId, userId.ToString())], "Test");
        return new UserAvatarController(service)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) } }
        };
    }

    [Test]
    public async Task GetMyAvatar_WhenTheUserHasNoPicture_ReturnsNoContent()
    {
        var controller = SignedInController(userId: 7);

        var result = await controller.GetMyAvatar();

        // No picture is a normal state, not a missing resource: 204 keeps the browser console free of 404 errors.
        result.Should().BeOfType<NoContentResult>();
    }
}
