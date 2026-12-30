namespace DS9.Domain;
public enum Direction { In,Out }
public sealed record AttendanceEvent(Guid EventId,Guid PersonId,DateTimeOffset At,Direction Direction);
public sealed class AttendanceLog{
 private readonly Dictionary<Guid,AttendanceEvent> events=new();
 private readonly Dictionary<Guid,AttendanceEvent> latest=new();
 public bool Record(AttendanceEvent e){
  if(e.EventId==Guid.Empty||e.PersonId==Guid.Empty||!Enum.IsDefined(e.Direction))throw new ArgumentException("Invalid event");
  if(events.TryGetValue(e.EventId,out var existing)){if(existing!=e)throw new InvalidOperationException("Identifier conflict");return false;}
  if(latest.TryGetValue(e.PersonId,out var previous)){if(e.At<=previous.At||e.Direction==previous.Direction)throw new InvalidOperationException("Out-of-order or repeated direction");}
  else if(e.Direction!=Direction.In)throw new InvalidOperationException("First event must be check-in");
  events.Add(e.EventId,e);latest[e.PersonId]=e;return true;
 }
 public bool IsPresent(Guid person)=>latest.TryGetValue(person,out var e)&&e.Direction==Direction.In;
}
