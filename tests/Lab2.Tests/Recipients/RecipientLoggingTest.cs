using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using Itmo.ObjectOrientedProgramming.Lab2.Loggers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Adapters;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Decorates;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Recipients;

public class RecipientLoggingTest
{
    [Fact]
    public void LoggingMessage()
    {
        ILogger mockLogger = Substitute.For<ILogger>();

        var converter = new MarkdownConvert();
        var formatter = new ConsoleFormatter(converter);
        var archiver = new FormatArchiver(formatter);
        var recipient = new ArchiverRecipientAdapter(archiver);
        var loggingRecipient = new LoggingRecipientDecorator(recipient, mockLogger);
        var message = new Message("Test", "Body", 7);

        loggingRecipient.ReceiveMessage(message);

        mockLogger.Received(1).Log(Arg.Any<string>());
        mockLogger.Received(1).Log(Arg.Is<string>(s => s.Contains("Test")));
    }
}