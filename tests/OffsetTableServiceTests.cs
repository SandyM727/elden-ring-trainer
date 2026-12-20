using EldenRingTrainer.Core.Services;
using Xunit;

namespace EldenRingTrainer.Tests;

public class OffsetTableServiceTests
{
    [Fact]
    public void LoadForVersion_MissingFile_ReturnsZeroCount()
    {
        var svc = new OffsetTable