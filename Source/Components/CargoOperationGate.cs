// Copyright (c) 2026 Sanctuary contributors. MIT.
namespace Sanctuary.ModularTruck
{
    using System;
    using System.Collections.Concurrent;
    using System.Threading;

    /// <summary>Exclusion par camion ET stockage, conservée pendant tous les await.
    /// Ne remplace pas un journal durable ni les verrous d'inventaire Eco.</summary>
    public sealed class CargoOperationGate : IDisposable
    {
        static readonly ConcurrentDictionary<Guid, byte> Held = new();
        readonly Guid truck;
        readonly Guid cargo;
        int disposed;

        CargoOperationGate(Guid truck, Guid cargo) { this.truck = truck; this.cargo = cargo; }

        public static CargoOperationGate TryAcquire(Guid truck, Guid cargo)
        {
            if (truck == Guid.Empty || cargo == Guid.Empty) throw new ArgumentException("Identité persistante requise.");
            if (!Held.TryAdd(truck, 0)) return null;
            if (cargo != truck && !Held.TryAdd(cargo, 0))
            {
                Held.TryRemove(truck, out _);
                return null;
            }
            return new CargoOperationGate(truck, cargo);
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref disposed, 1) != 0) return;
            if (cargo != truck) Held.TryRemove(cargo, out _);
            Held.TryRemove(truck, out _);
        }
    }
}
