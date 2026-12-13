using Sanctuary.ModularTruck;

int passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    Console.WriteLine("PASS " + name); passed++;
}
var truck=Guid.NewGuid(); var cargo=Guid.NewGuid();
var first=CargoOperationGate.TryAcquire(truck,cargo);
Check(first != null,"première acquisition");
Check(CargoOperationGate.TryAcquire(truck,Guid.NewGuid()) == null,"exclusion de deux actions sur le camion");
Check(CargoOperationGate.TryAcquire(Guid.NewGuid(),cargo) == null,"exclusion de deux camions sur le stockage");
Check(CargoOperationGate.TryAcquire(cargo,truck) == null,"ordre inversé sans attente ni interblocage");
first.Dispose(); first.Dispose();
using(var next=CargoOperationGate.TryAcquire(truck,cargo)) Check(next != null,"libération idempotente");
var independentTruck=Guid.NewGuid(); var blockedCargo=Guid.NewGuid();
using(var hold=CargoOperationGate.TryAcquire(Guid.NewGuid(),blockedCargo))
{
    Check(CargoOperationGate.TryAcquire(independentTruck,blockedCargo)==null,"conflit de stockage");
    using var free=CargoOperationGate.TryAcquire(independentTruck,Guid.NewGuid());
    Check(free!=null,"absence de fuite de verrou après échec partiel");
}
using(var pending=CargoOperationGate.TryAcquire(truck,cargo))
{
    await Task.Delay(20);
    Check(CargoOperationGate.TryAcquire(truck,cargo)==null,"verrou conservé pendant un await");
}
var ready=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var owner=Task.Run(async()=>{using var lease=CargoOperationGate.TryAcquire(truck,cargo); ready.SetResult(); await release.Task;});
await ready.Task;
var attempts=await Task.WhenAll(Enumerable.Range(0,1000).Select(_=>Task.Run(()=>CargoOperationGate.TryAcquire(truck,cargo))));
Check(attempts.All(x=>x==null),"1000 actions concurrentes refusées pendant une opération");
release.SetResult(); await owner;
using(var after=CargoOperationGate.TryAcquire(truck,cargo)) Check(after!=null,"réutilisation après contention");
try { using var lease=CargoOperationGate.TryAcquire(truck,cargo); throw new InvalidOperationException("simulation"); }
catch(InvalidOperationException) { }
using(var recovered=CargoOperationGate.TryAcquire(truck,cargo)) Check(recovered!=null,"libération après exception");
try { CargoOperationGate.TryAcquire(Guid.Empty,cargo); throw new Exception("identité vide acceptée"); }
catch(ArgumentException) { Check(true,"refus identité vide"); }
Console.WriteLine($"{passed} tests C# réussis. Aucun test Eco exécuté par cette suite.");
