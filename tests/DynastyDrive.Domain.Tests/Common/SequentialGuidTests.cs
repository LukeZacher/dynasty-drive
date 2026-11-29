using System.Data.SqlTypes;
using DynastyDrive.Domain.Common;

namespace DynastyDrive.Domain.Tests.Common;

public class SequentialGuidTests
{
    [Fact]
    public void New_GeneratesIdsThatSqlServerSortsInCreationOrder()
    {
        Guid previous = SequentialGuid.New();

        for (int i = 0; i < 1000; i++)
        {
            Guid current = SequentialGuid.New();

            Assert.True(new SqlGuid(previous).CompareTo(new SqlGuid(current)) < 0);

            previous = current;
        }
    }
}
