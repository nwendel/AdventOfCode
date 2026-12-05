using AdventOfCode.Common;

namespace AdventOfCode.Tests.Common;

public class BreadthFirstSearchTests
{
    [Fact]
    public void TryNext_NothingVisited_ReturnsOnlyStart()
    {
        var search = new BreadthFirstSearch<int>(7);

        var first = search.TryNext(out var node);
        var second = search.TryNext(out _);

        Assert.True(first);
        Assert.Equal(7, node);
        Assert.False(second);
        Assert.Equal(new[] { 7 }, search.Visited);
    }

    [Fact]
    public void TryAdd_Line_VisitsAllNodesWithDistances()
    {
        var search = new BreadthFirstSearch<int>(0);

        while (search.TryNext(out var node))
        {
            if (node < 5)
            {
                search.TryAdd(node + 1);
            }
        }

        Assert.Equal(new[] { 0, 1, 2, 3, 4, 5 }, search.Visited.Order());
        Assert.Equal(0, search.DistanceTo(0));
        Assert.Equal(5, search.DistanceTo(5));
    }

    [Fact]
    public void TryAdd_AlreadyVisited_KeepsShortestDistance()
    {
        var search = new BreadthFirstSearch<int>(0);

        while (search.TryNext(out var node))
        {
            if (node == 0)
            {
                search.TryAdd(1);
                search.TryAdd(2);
            }

            if (node == 1)
            {
                search.TryAdd(2);
            }
        }

        Assert.Equal(1, search.DistanceTo(2));
        Assert.Equal(new[] { 0, 2 }, search.PathTo(2));
    }

    [Fact]
    public void TryAdd_ItemsWithToNode_VisitsEachConvertedItem()
    {
        var search = new BreadthFirstSearch<int>(0);
        var steps = new[] { 1, 2 };

        while (search.TryNext(out var node))
        {
            if (node < 4)
            {
                search.TryAdd(steps, x => node + x);
            }
        }

        Assert.Equal(new[] { 0, 1, 2, 3, 4, 5 }, search.Visited.Order());
        Assert.Equal(2, search.DistanceTo(4));
        Assert.Equal(3, search.DistanceTo(5));
    }

    [Fact]
    public void PathTo_Line_ReturnsPathFromStart()
    {
        var search = new BreadthFirstSearch<int>(0);

        while (search.TryNext(out var node))
        {
            if (node < 5)
            {
                search.TryAdd(node + 1);
            }
        }

        Assert.Equal(new[] { 0, 1, 2, 3 }, search.PathTo(3));
    }

    [Fact]
    public void PathTo_Start_ReturnsOnlyStart()
    {
        var search = new BreadthFirstSearch<int>(3);

        Assert.Equal(new[] { 3 }, search.PathTo(3));
    }

    [Fact]
    public void Contains_NotVisited_ReturnsFalse()
    {
        var search = new BreadthFirstSearch<int>(0);

        Assert.True(search.Contains(0));
        Assert.False(search.Contains(1));
    }

    [Fact]
    public void TryAdd_GridWithWall_FindsShortestDistanceAroundWall()
    {
        var grid = new Matrix2<char>(3, 3);
        grid[1, 0] = '#';
        grid[1, 1] = '#';

        var start = new Position2(0, 0);
        var goal = new Position2(2, 0);
        var search = new BreadthFirstSearch<Position2>(start);

        while (search.TryNext(out var position))
        {
            foreach (var next in position.Adjacent4)
            {
                if (grid.Contains(next) && grid[next] != '#')
                {
                    search.TryAdd(next);
                }
            }
        }

        Assert.Equal(6, search.DistanceTo(goal));
        Assert.Equal(7, search.PathTo(goal).Length);
        Assert.Equal(7, search.Visited.Count());
    }
}
