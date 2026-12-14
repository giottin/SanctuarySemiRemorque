# Architecture and assets

[Français](../fr/architecture.md)

The runtime consists of 16 C# source files. Eco compiles them in `Mods/UserCode/SanctuaryModularTruck`. Do not rename classes, prefab roots or recipe identifiers casually: saved items, persistent data and client lookup depend on them.

| Directory | Role |
|---|---|
| `Source/Vehicles` | SemiTruckObject, SemiTruckItem, universal container, carrier interaction and recipes |
| `Source/CargoModules` | Registry of five cargo kinds, specialized objects/items/recipes and ground occupancy/pipe ports |
| `Source/Components` | Lifting, mass visuals, storage, permissions, fluid recovery, highlighting, own paint and rear text |
| `Source/Inventory` | Atomic transfers, per-kind item/stack restrictions and recovery/read-only access rules |
| `Source/Configuration` | Lazy plugin configuration, defaults, validation and migrations |
| `AssetsSource/Shaders` | Sanctuary-authored paint and plate shaders |
| `Tools/Blender` | Procedural sources for the five bodies, icons and native-reference paint-mask projection |
| `Tools/Unity` | Build and validation methods using Unity-native components |
| `UnityProject` | Minimal Unity project; generated/proprietary assets are local-only |
| `Tests` | Dependency-free gate checks and optional game/bundle integration checks |
| `configs`, `docs`, `licenses` | Generic example, bilingual documentation and original MIT notice |

`CargoModuleRegistry` binds kind to object/item type and limits. `SemiContainerCarrierComponent` is split across the vehicle and component files: it uses the integrated technical carrier slot, a separate read-only carried-container slot and cargo storage. A truck/cargo `CargoOperationGate` prevents overlapping operations. `CargoTransferService` uses native InventoryChangeSet transactions; recovery fields protect partial operations. Ground authority is checked again; per-container consumer permissions travel as persistent data, while destination land rights remain destination rights.

The lift lasts 6.266667 seconds, with a timed grab/release and a native driving-controller lock that keeps the engine running. Server state selects client clips and collision states. Cargo anchors preserve unit scale. Tankers preserve actual native fluid identity/quantity and reject incompatible mixed/connected transfers. Stockpile blocks are native real-item representations arranged by stored mass, rather than stretched meshes.

Truck PaintData is not repeatedly replaced. The carried item retains its own PaintableComponent persistent data; nine native Animator float channels drive its RGB colors. Motifs remain in metadata and on the ground object; the mounted rendering uses solid colors. The text plate uses 200 glyph slots driven by native Animator parameters, with a locally generated atlas and no new client script. The font artwork itself is excluded from Git.

The assembled client bundle preserves original managed schemas and uses the installed client’s runtime components. 0.4.1’s imported MaterialEvents path caused clone failures and was removed. Do not add a new serialized client Behaviour merely because its field tree parses: test actual IL2CPP cloning and client joins. Wheel radius is 0.361 m; other wheel settings and vehicle mass are retained. The rear frame is rigid with the cab, not a separately articulated trailer.

Excluded native geometry, textures, animation clips and the original truck bundle must be obtained locally and lawfully. No Eco assembly, ModKit/Dev Pack source, RCC implementation, Elixr component or StorageMore asset is included. Generated outputs can contain third-party content and must stay ignored until redistribution rights are established.

Version 0.4.5 reuses the installed native DumpsterTruckController and DumpsterSetdownControl for pickup/setdown/Shift controls. An empty hidden DumpsterCarrierComponent supplies the native view contract. A version-specific adapter routes only that Sanctuary bridge through the existing atomic transfers and preserves the original RPC delegates for other vehicles. Its reflection binding is checked by the isolated server tests. The native sampler is separate from the visible lift rig. Loaded pose is resynchronized after inventory restoration and during normal ticks.
