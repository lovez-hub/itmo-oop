using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Archivers;

public class FormatArchiverTest
{
    [Fact]
    public void CallCountMethod()
    {
        IFormatter mockFormatter = Substitute.For<IFormatter>();

        var message = new Message("Title", "Body", 7);
        var archiver = new FormatArchiver(mockFormatter);

        archiver.Archive(message);

        mockFormatter.Received(1).Format(message);
    }
}