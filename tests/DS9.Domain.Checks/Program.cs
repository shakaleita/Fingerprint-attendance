using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var l=new AttendanceLog();var p=Guid.NewGuid();var t=DateTimeOffset.UnixEpoch;var e=new AttendanceEvent(Guid.NewGuid(),p,t,Direction.In);Check(l.Record(e));Check(!l.Record(e));Check(l.IsPresent(p));Reject(()=>l.Record(e with{Direction=Direction.Out}));Reject(()=>l.Record(new(Guid.NewGuid(),p,t.AddHours(1),Direction.In)));Check(l.Record(new(Guid.NewGuid(),p,t.AddHours(2),Direction.Out)));Check(!l.IsPresent(p));
Console.WriteLine($"PASS: {passed} domain assertions");
