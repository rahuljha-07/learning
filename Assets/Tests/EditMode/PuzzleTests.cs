using NUnit.Framework;
using Statue.WaterSort;
using Statue.Core;
using System;
public class PuzzleTests {
    private Puzzle Sample()=>new Puzzle(2,new[]{new[]{1,2},new[]{2,1},Array.Empty<int>()});
    [Test] public void SolverPathReplays(){var state=Sample();var result=Solver.Solve(state);Assert.AreEqual(SolveStatus.Solved,result.Status);foreach(var move in result.Path)state=state.Pour(move.From,move.To);Assert.IsTrue(state.Solved);}
    [Test] public void IllegalMoveCannotChangeState(){var state=Sample();Assert.AreEqual(0,state.PourAmount(0,1));Assert.Throws<InvalidOperationException>(()=>state.Pour(0,1));}
    [Test] public void UndoRestoresState(){var s=new PuzzleSession(Sample());Assert.IsTrue(s.TryPour(0,2));Assert.IsTrue(s.Undo());Assert.AreEqual(s.Initial.Key(),s.Current.Key());}
    [Test] public void SnapshotIsDefensive(){var s=Sample();s.Tube(0)[0]=99;Assert.AreEqual(1,s.Tube(0)[0]);}
    [Test] public void BudgetIsNotUnsolvable(){Assert.AreEqual(SolveStatus.BudgetExceeded,Solver.Solve(Sample(),1).Status);}
    [Test] public void RewardAndShopIdempotent(){var p=new ProgressData();Assert.IsTrue(Economy.Grant(p,"one",20));Assert.IsFalse(Economy.Grant(p,"one",20));Assert.IsTrue(Economy.Buy(p,"coral",10));Assert.IsFalse(Economy.Buy(p,"coral",10));Assert.AreEqual(10,p.coins);}
    [Test] public void NoLiveServices(){Assert.IsFalse(new DisabledAds().Available);Assert.AreEqual(PurchaseStatus.Unavailable,new DisabledPurchases().Purchase("sku","id"));}
}
