using System;
using System.Collections.Generic;
using System.Linq;

namespace Labyrinth
{
    public enum Mode { Classic, Junior }
    public enum Stage { Shift, Move, Finished }
    [Serializable] public struct Tile
    {
        public int id, exits, treasure;
        public bool fixedTile;
        public Tile(int id, int exits, int treasure=-1, bool fixedTile=false)
        { this.id=id;this.exits=exits;this.treasure=treasure;this.fixedTile=fixedTile; }
        public Tile Rotated(int turns) { var t=this;for(int i=0;i<((turns%4+4)%4);i++)t.exits=((t.exits<<1)&15)|(t.exits>>3);return t; }
    }
    [Serializable] public sealed class Pawn
    {
        public int position, home, color, found;
        public int[] cards;
        public Pawn Copy() { var p=(Pawn)MemberwiseClone();p.cards=(int[])cards.Clone();return p; }
    }
    [Serializable] public sealed class Match
    {
        public int format=1, size, turn, forbidden=-1, rounds=1, sharedIndex, difficulty=1, junctions=4;
        public Mode mode;
        public Stage stage;
        public Tile[] board;
        public Tile spare;
        public Pawn[] pawns;
        public int[] sharedCards, winners;
        public Match Copy()
        {
            var g=(Match)MemberwiseClone();g.board=(Tile[])board.Clone();g.pawns=pawns.Select(p=>p.Copy()).ToArray();
            g.sharedCards=(int[])sharedCards.Clone();g.winners=(int[])winners.Clone();return g;
        }
        public int Target(int who) => mode==Mode.Junior?(sharedIndex<sharedCards.Length?sharedCards[sharedIndex]:-1):
            (pawns[who].found<pawns[who].cards.Length?pawns[who].cards[pawns[who].found]:-1);
        public int FindTreasure(int treasure) { for(int i=0;i<board.Length;i++)if(board[i].treasure==treasure)return i;return -1; }
        public int Goal(int who) { int t=Target(who);return t<0?pawns[who].home:FindTreasure(t); }
        public bool CanDirectJunior => mode==Mode.Junior && stage==Stage.Shift && Goal(turn)>=0 && Reachable(pawns[turn].position).Contains(Goal(turn));
        public int EdgeCount => (size-1)*2;
        public int Opposite(int edge) => (edge+(size-1))%EdgeCount;
        public int[] Line(int edge)
        {
            int per=(size-1)/2, side=edge/per, row=1+2*(edge%per);
            var line=new int[size];for(int i=0;i<size;i++)line[i]=side==0?i*size+row:side==1?row*size+size-1-i:side==2?(size-1-i)*size+row:row*size+i;
            return line;
        }
        public bool Shift(int edge,int rotation)
        {
            if(stage!=Stage.Shift||edge<0||edge>=EdgeCount||edge==forbidden)return false;
            int[] line=Line(edge);Tile outTile=board[line[size-1]];
            for(int i=size-1;i>0;i--)board[line[i]]=board[line[i-1]];
            board[line[0]]=spare.Rotated(rotation);spare=outTile;
            foreach(var p in pawns){int i=Array.IndexOf(line,p.position);if(i>=0)p.position=line[(i+1)%size];}
            forbidden=Opposite(edge);stage=Stage.Move;return true;
        }
        public List<int> Reachable(int from)
        {
            var found=new List<int>();if(from<0||from>=board.Length)return found;
            var seen=new bool[board.Length];var q=new Queue<int>();q.Enqueue(from);seen[from]=true;
            while(q.Count>0){int p=q.Dequeue();found.Add(p);foreach(int n in Neighbours(p))if(!seen[n]){seen[n]=true;q.Enqueue(n);}}
            return found;
        }
        public IEnumerable<int> Neighbours(int p)
        {
            int x=p%size,y=p/size;int[] dx={0,1,0,-1},dy={-1,0,1,0};
            for(int d=0;d<4;d++)if((board[p].exits&(1<<d))!=0){int xx=x+dx[d],yy=y+dy[d];if(xx<0||yy<0||xx>=size||yy>=size)continue;int n=yy*size+xx;if((board[n].exits&(1<<((d+2)%4)))!=0)yield return n;}
        }
        public List<int> Path(int from,int to)
        {
            var parents=Enumerable.Repeat(-1,board.Length).ToArray();var q=new Queue<int>();q.Enqueue(from);parents[from]=from;
            while(q.Count>0){int p=q.Dequeue();if(p==to)break;foreach(int n in Neighbours(p))if(parents[n]<0){parents[n]=p;q.Enqueue(n);}}
            var result=new List<int>();if(to<0||to>=board.Length||parents[to]<0)return result;
            for(int p=to;;p=parents[p]){result.Add(p);if(p==from)break;}result.Reverse();return result;
        }
        public bool Move(int to)
        {
            bool direct=CanDirectJunior && to==Goal(turn);
            if(stage!=Stage.Move&&!direct)return false;
            if(!Reachable(pawns[turn].position).Contains(to))return false;
            var pawn=pawns[turn];pawn.position=to;int target=Target(turn);
            if(target>=0 && board[to].treasure==target)
            {
                pawn.found++;
                if(mode==Mode.Junior && ++sharedIndex==sharedCards.Length)
                {int best=pawns.Max(p=>p.found);winners=Enumerable.Range(0,pawns.Length).Where(i=>pawns[i].found==best).ToArray();stage=Stage.Finished;return true;}
            }
            if(mode==Mode.Classic&&pawn.found==pawn.cards.Length&&to==pawn.home)
            {winners=new[]{turn};stage=Stage.Finished;return true;}
            turn=(turn+1)%pawns.Length;if(turn==0)rounds++;stage=Stage.Shift;return true;
        }
        public void Validate()
        {
            if(format!=1||size!=(mode==Mode.Classic?7:5)||board==null||board.Length!=size*size||pawns==null||pawns.Length<2||pawns.Length>4||turn<0||turn>=pawns.Length)throw new Exception("Invalid match");
            var all=board.Concat(new[]{spare}).ToArray();if(all.Select(t=>t.id).Distinct().Count()!=all.Length||all.Any(t=>t.exits<1||t.exits>15)||spare.fixedTile)throw new Exception("Invalid tiles");
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)if(board[y*size+x].fixedTile!=(x%2==0&&y%2==0))throw new Exception("Fixed tile moved");
            int count=mode==Mode.Classic?24:12;if(all.Count(t=>t.treasure>=0)!=count||all.Where(t=>t.treasure>=0).Select(t=>t.treasure).Distinct().Count()!=count)throw new Exception("Invalid treasures");
            if(pawns.Any(p=>p.position<0||p.position>=board.Length||p.home<0||p.home>=board.Length||p.found<0))throw new Exception("Invalid pawn");
            if(mode==Mode.Classic&&pawns.SelectMany(p=>p.cards).Distinct().Count()!=24)throw new Exception("Invalid cards");
            if(sharedIndex<0||sharedIndex>sharedCards.Length)throw new Exception("Invalid shared target");
        }
        static void Shuffle<T>(IList<T> a,Random r) { for(int i=a.Count-1;i>0;i--){int j=r.Next(i+1);T t=a[i];a[i]=a[j];a[j]=t;} }
        public static Match Create(Mode mode,int opponents,int difficulty,int seed,int junctions=4)
        {
            var r=new Random(seed);int n=mode==Mode.Classic?7:5;var g=new Match{mode=mode,size=n,board=new Tile[n*n],stage=Stage.Shift,difficulty=difficulty,junctions=Math.Max(0,Math.Min(4,junctions)),sharedCards=Array.Empty<int>(),winners=Array.Empty<int>()};
            int[] masks=mode==Mode.Classic?new[]{6,14,14,12,7,7,14,13,7,11,13,13,3,11,11,9}:new[]{6,14,12,7,10,13,3,11,9};
            int[] fixedTargets=mode==Mode.Classic?new[]{-1,0,1,-1,2,3,4,5,6,7,8,9,-1,10,11,-1}:new[]{-1,0,-1,1,2,3,-1,4,-1};
            int id=0,k=0;for(int y=0;y<n;y+=2)for(int x=0;x<n;x+=2)g.board[y*n+x]=new Tile(id++,masks[k],fixedTargets[k++],true);
            var loose=new List<Tile>();
            if(mode==Mode.Classic)
            {
                for(int i=0;i<13;i++)loose.Add(new Tile(id++,5));
                for(int i=0;i<15;i++)loose.Add(new Tile(id++,3,i<6?12+i:-1));
                for(int i=0;i<6;i++)loose.Add(new Tile(id++,7,18+i));
            }
            else
            {
                // Original 20847 components: seven illustrated T pieces, two straights,
                // four plain corners and four reversible corner/intersection pieces.
                for(int i=0;i<4;i++)loose.Add(new Tile(id++,i<g.junctions?15:3));
                for(int i=0;i<4;i++)loose.Add(new Tile(id++,3));
                for(int i=0;i<2;i++)loose.Add(new Tile(id++,5));
                for(int i=0;i<7;i++)loose.Add(new Tile(id++,7,5+i));
            }
            Shuffle(loose,r);k=0;for(int i=0;i<g.board.Length;i++)if(!g.board[i].fixedTile)g.board[i]=loose[k++].Rotated(r.Next(4));g.spare=loose[k].Rotated(r.Next(4));
            var cards=Enumerable.Range(0,mode==Mode.Classic?24:12).ToArray();Shuffle(cards,r);
            int players=Math.Max(2,Math.Min(4,opponents+1));g.pawns=new Pawn[players];
            int[] homes=players==2?new[]{0,n*n-1}:new[]{0,n-1,n*n-1,n*(n-1)};
            int[] colors=players==2?new[]{0,2}:new[]{0,1,2,3};
            for(int i=0;i<players;i++)g.pawns[i]=new Pawn{home=homes[i],position=homes[i],color=colors[i],cards=mode==Mode.Classic?cards.Skip(i*(24/players)).Take(24/players).ToArray():Array.Empty<int>()};
            if(mode==Mode.Junior)g.sharedCards=cards;
            g.Validate();return g;
        }
    }
    public struct Decision { public int edge, rotation, to;public float score; }
    public static class Opponent
    {
        // Only the acting player's current card is consulted. No other private card or future card is inspected.
        public static Decision Choose(Match match)
        {
            if(match.difficulty==0)return BeginnerOpponent.Choose(match);
            int who=match.turn;var options=new List<Decision>();
            if(match.CanDirectJunior)return new Decision{edge=-1,to=match.Goal(who)};
            for(int edge=0;edge<match.EdgeCount;edge++)for(int rotation=0;rotation<4;rotation++)
            {
                var g=match.Copy();if(!g.Shift(edge,rotation))continue;int target=g.Goal(who);var reachable=g.Reachable(g.pawns[who].position);
                foreach(int to in reachable)
                {
                    float score;
                    if(to==target)score=100000;
                    else if(target>=0)score=-12*(Math.Abs(to%g.size-target%g.size)+Math.Abs(to/g.size-target/g.size));
                    else score=-30;
                    score+=reachable.Count*.12f;
                    if(g.mode==Mode.Junior&&target>=0&&g.Reachable(g.pawns[(who+1)%g.pawns.Length].position).Contains(target))score-=35;
                    options.Add(new Decision{edge=edge,rotation=rotation,to=to,score=score});
                }
            }
            var best=options.OrderByDescending(x=>x.score).Take(match.difficulty==0?32:12).ToList();
            if(match.difficulty==2 && best[0].score<99999)
            {
                for(int i=0;i<best.Count;i++)
                {
                    var d=best[i];var g=match.Copy();g.Shift(d.edge,d.rotation);g.pawns[who].position=d.to;g.stage=Stage.Shift;
                    bool soon=false;int nearest=50;
                    for(int e=0;e<g.EdgeCount;e++)for(int rot=0;rot<4;rot++)
                    {
                        var next=g.Copy();if(!next.Shift(e,rot))continue;int goal=next.Goal(who);if(goal<0)continue;
                        var reach=next.Reachable(next.pawns[who].position);if(reach.Contains(goal))soon=true;
                        foreach(int p in reach)nearest=Math.Min(nearest,Math.Abs(p%g.size-goal%g.size)+Math.Abs(p/g.size-goal/g.size));
                    }
                    d.score+=(soon?38:0)-nearest*3;best[i]=d;
                }
            }
            best=best.OrderByDescending(x=>x.score).ToList();
            var random=new Random(match.rounds*7919+who*3571+match.spare.id*997);
            return best[match.difficulty==0?random.Next(Math.Min(8,best.Count)):0];
        }
    }
}
