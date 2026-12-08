using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Statue.WaterSort;

public sealed class SolverTests
{
    [Test]
    public void AsyncSolverReplaysShortestPathFromImmutableSnapshot()
    {
        var initial = Sample();
        string key = initial.Key();

        var result = CompleteWorker(Solver.SolveAsync(initial));

        Assert.That(result.Status, Is.EqualTo(SolveStatus.Solved));
        Assert.That(result.Path.Count, Is.EqualTo(3));
        var state = initial;
        foreach (var move in result.Path)
            state = state.Pour(move.From, move.To);

        Assert.That(state.Solved, Is.True);
        Assert.That(initial.Key(), Is.EqualTo(key));
    }

    [Test]
    public void AsyncSolverEnforcesStateBudget()
    {
        var result = CompleteWorker(Solver.SolveAsync(Sample(), maxStates: 1));

        Assert.That(result.Status, Is.EqualTo(SolveStatus.BudgetExceeded));
        Assert.That(result.Visited, Is.EqualTo(1));
        Assert.That(result.Path, Is.Empty);
    }

    [Test]
    public void AsyncSolverHonorsCancellation()
    {
        using (var cancellation = new CancellationTokenSource())
        {
            cancellation.Cancel();

            var worker = Solver.SolveAsync(Sample(), cancellationToken: cancellation.Token);
            Assert.Catch<OperationCanceledException>(() => worker.GetAwaiter().GetResult());
        }
    }

    [Test]
    public void ExhaustedSearchIsUnsolvable()
    {
        var stuck = new Puzzle(2, new[] { new[] { 1, 2 }, new[] { 2, 1 } });

        var result = Solver.Solve(stuck, maxStates: 1);

        Assert.That(result.Status, Is.EqualTo(SolveStatus.Unsolvable));
        Assert.That(result.Path, Is.Empty);
    }

    [Test]
    public void BudgetOfOneCanRecognizeAnAlreadySolvedBoard()
    {
        var solved = new Puzzle(2, new[] { new[] { 1, 1 }, Array.Empty<int>() });

        var result = Solver.Solve(solved, maxStates: 1);

        Assert.That(result.Status, Is.EqualTo(SolveStatus.Solved));
        Assert.That(result.Visited, Is.EqualTo(1));
        Assert.That(result.Path, Is.Empty);
    }

    [Test]
    public void PourRespectsDestinationSpaceAndContiguousTopRun()
    {
        var state = new Puzzle(4, new[]
        {
            new[] { 1, 2, 2, 2 }, new[] { 3, 3, 2 }, new[] { 1, 1, 1, 3 },
            new[] { 3 }, Array.Empty<int>()
        });

        Assert.That(state.PourAmount(0, 1), Is.EqualTo(1));
        var afterFirstPour = state.Pour(0, 1);
        Assert.That(afterFirstPour.Tube(1), Is.EqualTo(new[] { 3, 3, 2, 2 }));
        Assert.That(afterFirstPour.PourAmount(0, 4), Is.EqualTo(2));
        var afterSecondPour = afterFirstPour.Pour(0, 4);
        Assert.That(afterSecondPour.Tube(0), Is.EqualTo(new[] { 1 }));
        Assert.That(afterSecondPour.Tube(4), Is.EqualTo(new[] { 2, 2 }));
    }

    [Test]
    public void CanonicalKeyIgnoresTubeOrderButRespectsTheLayers()
    {
        var original = Sample();
        var swapped = new Puzzle(2, new[] { new[] { 2, 1 }, Array.Empty<int>(), new[] { 1, 2 } });
        var different = new Puzzle(2, new[] { new[] { 1, 1 }, Array.Empty<int>(), new[] { 2, 2 } });

        Assert.That(original.Key(), Is.Not.EqualTo(swapped.Key()));
        Assert.That(original.Key(true), Is.EqualTo(swapped.Key(true)));
        Assert.That(original.Key(true), Is.Not.EqualTo(different.Key(true)));
    }

    private static Puzzle Sample() =>
        new Puzzle(2, new[] { new[] { 1, 2 }, new[] { 2, 1 }, Array.Empty<int>() });

    // The solver owns a background worker. Pumping the Editor's synchronization context
    // during NUnit execution can stall the full suite, so wait for just that bounded task.
    private static SolveResult CompleteWorker(Task<SolveResult> worker)
    {
        Assert.That(worker.Wait(TimeSpan.FromSeconds(10)), Is.True, "Solver worker did not finish.");
        return worker.GetAwaiter().GetResult();
    }
}
