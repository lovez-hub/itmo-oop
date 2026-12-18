using Itmo.ObjectOrientedProgramming.Lab2.Filters;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Adapters;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Decorates;
using Itmo.ObjectOrientedProgramming.Lab2.Users;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Recipients;

public class RecipientFilteringTest
{
    [Fact]
    public void FilteringLowPriority()
    {
        IUser mockUser = Substitute.For<IUser>();
        IFilter mockFilter = Substitute.For<IFilter>();

        mockFilter.ApplyFilter(Arg.Any<IMessage>()).Returns(false);

        var recipient = new UserRecipientAdapter(mockUser);
        var filteredrecipient = new FilteringRecipientDecorator(recipient, mockFilter);

        var message = new Message("Title", "Body", 5);

        filteredrecipient.ReceiveMessage(message);

        mockUser.DidNotReceive().RecieveMessage(Arg.Any<IMessage>());

        mockFilter.Received(1).ApplyFilter(message);
    }
}