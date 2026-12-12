using System;
using System.Collections.Generic;
using System.Linq;
namespace Labyrinth {
public static class BeginnerOpponent {
 // Intentionally narrow, fallible search. It has no access to opponents' private cards.
 public static Decision Choose(Match match) {
  int rivals=match.pawns.Length-1;
  if(match.mode==Mode.Junior)return ChooseLimited(match,1,.56+(rivals-1)*.095);
  return ChooseLimited(match,rivals==1?2:1,rivals==1?.25:rivals==2?.05:.20);
 }
 public static Decision ChooseLimited(Match match,int breadth,double wander) {
  int who=match.turn;var random=new Random(unchecked(match.rounds*7919+who*3571+match.spare.id*997+match.pawns[who].position*113));
  var shifts=new List<Decision>();for(int e=0;e<match.EdgeCount;e++)if(e!=match.forbidden)for(int r=0;r<4;r++)shifts.Add(new Decision{edge=e,rotation=r});
  for(int i=shifts.Count-1;i>0;i--){int j=random.Next(i+1);var d=shifts[i];shifts[i]=shifts[j];shifts[j]=d;}
  var candidates=new List<Decision>();
  if(match.CanDirectJunior&&random.NextDouble()>wander)return new Decision{edge=-1,to=match.Goal(who)};
  foreach(var shift in shifts.Take(breadth)){
   var g=match.Copy();if(!g.Shift(shift.edge,shift.rotation))continue;int goal=g.Goal(who);var reachable=g.Reachable(g.pawns[who].position);
   bool distracted=random.NextDouble()<wander;
   int to=distracted?reachable[random.Next(reachable.Count)]:reachable.OrderBy(p=>p==goal?-1000:goal<0?0:Math.Abs(p%g.size-goal%g.size)+Math.Abs(p/g.size-goal/g.size)).First();
   float score=to==goal?1000:goal<0?-50:-Math.Abs(to%g.size-goal%g.size)-Math.Abs(to/g.size-goal/g.size);
   candidates.Add(new Decision{edge=shift.edge,rotation=shift.rotation,to=to,score=score});
  }
  return candidates.OrderByDescending(x=>x.score).First();
 }
}
}
