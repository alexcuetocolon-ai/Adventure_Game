# Matriz de trazabilidad de requisitos

## Lección 2

| Requisito | Implementación | Evidencia de verificación | Estado |
| --- | --- | --- | --- |
| AGB-FR-008 — Una habitación puede contener cero o más objetos coleccionables. | `Room.Items`, `Room.PlaceItem` y `Program.ShowRoom` | La prueba `Room_StoresOriginalReferencesAndRejectsDuplicatePlacement` pasó. En el juego, `LOOK` mostró `Items: (none)` en `Entrance` y `Items: Copper Ring, Old Coin` en `Gallery`. | VERIFIED |
| AGB-FR-009 — El jugador puede recoger un objeto de la habitación actual. | `Player.TryTake` y el bloque `TAKE` de `Program.Main` | Las pruebas automatizadas de transferencia y rechazo pasaron. En `Gallery`, `TAKE Old Coin` puso la moneda en el inventario y `LOOK` mostró que solo quedaba `Copper Ring`. | VERIFIED |
| AGB-FR-010 — El jugador puede llevar varios objetos y consultar su inventario. | `Player.Inventory`, `Program.ShowInventory` y el bloque `INVENTORY` | La prueba `TryTake_CarriesOriginalItemsFromDifferentRooms` pasó. En el juego, `INVENTORY` mostró el inventario vacío al inicio y luego listó `Old Coin` y `Brass Token` con sus descripciones. | VERIFIED |
| AGB-FR-011 — El jugador puede soltar un objeto del inventario en la habitación actual. | `Player.TryDrop`, `Room.PlaceItem` y el bloque `DROP` de `Program.Main` | La prueba `TryDrop_PersistsThroughTravelAndCanBeRetaken` pasó. En el juego, `DROP Old Coin` dejó la moneda en `Archive`, `LOOK` la mostró allí y `TAKE Old Coin` permitió recogerla de nuevo. | VERIFIED |
| AGB-RULE-001 — Cada objeto físico debe ocupar una ubicación válida en el juego. | Colocación inicial en `Program.Main` y transferencias mediante `Player.TryTake` y `Player.TryDrop` | Las pruebas confirmaron que los objetos de ejemplo pasan de la habitación al inventario y viceversa. Todavía es posible colocar la misma instancia en dos habitaciones durante la configuración inicial. | PARTIAL |
| AGB-RULE-002 — Recoger y soltar transfiere el mismo objeto entre la habitación y el inventario. | `Player.TryTake` y `Player.TryDrop` | Las pruebas usaron `Assert.Same` para comprobar que la moneda original cambia de ubicación. Los intentos rechazados conservaron el contenido de ambas listas. | VERIFIED |
| AGB-RULE-003 — Los cambios en los objetos persisten durante la partida. | Colecciones de `Room` y `Player` | `TryDrop_PersistsThroughTravelAndCanBeRetaken` confirmó que la moneda sigue en `Archive` al salir y regresar. La evidencia cubre los objetos de la Lección 2. | PARTIAL |
| AGB-FR-002 — El juego muestra la descripción y el contenido visible de la habitación. | `Program.ShowRoom` | El juego mostró las descripciones y los objetos de `Entrance`, `Gallery` y `Archive`. La visibilidad en habitaciones oscuras queda pendiente. | PARTIAL |
| AGB-FR-001 — El juego contiene varias habitaciones conectadas. | `Room.Connect` y configuración del mapa en `Program.Main` | En el juego, `GO EAST` y `GO NORTH` permitieron recorrer `Entrance`, `Gallery` y `Archive`. La prueba de soltar y volver a recoger también comprobó el viaje de ida y vuelta entre `Gallery` y `Archive`. | VERIFIED |
| AGB-FR-003 — El jugador puede moverse por una salida disponible. | `Player.TryMove` y el bloque `GO` de `Program.Main` | Las pruebas y el recorrido manual confirmaron el movimiento por salidas disponibles. El bloqueo por puertas cerradas queda pendiente. | PARTIAL |
| AGB-FR-004 — Un movimiento inválido conserva la ubicación del jugador y muestra un mensaje. | `Player.TryMove` y el bloque `GO` de `Program.Main` | `GO UP` mostró un mensaje de dirección inválida y el jugador permaneció en `Entrance`. Las puertas cerradas y otros bloqueos quedan pendientes. | PARTIAL |
| AGB-NFR-001 — El juego ofrece una interfaz de texto. | Bucle de comandos de `Program.Main` | Las pruebas manuales confirmaron que la consola acepta `GO`, `LOOK`, `TAKE`, `DROP`, `INVENTORY` y `QUIT`. | VERIFIED |
| AGB-NFR-002 — El juego muestra mensajes que explican el resultado de las acciones. | `Player.TryTake`, `Player.TryDrop` y mensajes de `Program.Main` | La consola confirmó cuándo se recogió o soltó la moneda y explicó por qué se rechazó el segundo `DROP`. La evidencia cubre los comandos de la Lección 2. | PARTIAL |
| AGB-NFR-003 — El juego maneja entradas inválidas sin cerrarse inesperadamente. | `Program.NormalizeInput` y validación de comandos en `Program.Main` | `DROP` sin nombre, `INVENTORY NOW`, `GO UP`, `LOOK NOW` y `JUMP` recibieron mensajes de rechazo. La consola siguió aceptando comandos. La evidencia cubre las entradas probadas en esta lección. | PARTIAL |

## Lección 3
| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
| --- | --- | --- | --- |
| AGB-FR-002 | PARTIAL | `Program.ShowRoom` mostró la descripción, las salidas y los objetos de Gallery durante la prueba manual. | La visibilidad con fuentes de luz activas se cubre en una lección posterior. |
| AGB-FR-003 | PARTIAL | `Player.TryMove` y `DarknessStateTests`. En la prueba manual, `GO EAST` llevó a Gallery y `GO NORTH` llevó a Archive. | El movimiento funciona en el mapa actual. Las puertas y los pasajes bloqueados se cubren más adelante. |
| AGB-FR-004 | PARTIAL | `DarknessStateTests` confirmó que un movimiento rechazado conserva la habitación actual y `ReturnDirection`. | La prueba cubre una salida inexistente y una dirección inválida. |
| AGB-FR-005 | PARTIAL | `Room.IsLit` y `Program.ShowRoom`. Al entrar a Archive, apareció el aviso de oscuridad y quedaron ocultos la descripción, las salidas y los objetos. | La iluminación con la lámpara se cubre en una lección posterior. |
| AGB-FR-006 | PARTIAL | `Player.ReturnDirection` y `GrueCommandTests`. En las pruebas manuales, `GO SOUTH` permitió regresar a Gallery y `GO UP` activó al Grue. En Archive, el Grue interrumpió TAKE BRASS TOKEN. En el depurador, Brass Token seguía en la sala y player.Inventory.Count era 0 tanto al entrar en la rama del Grue como justo antes de break;. | Quedan pendientes las excepciones relacionadas con la lámpara y la pérdida de luz. |
| AGB-FR-024 | PARTIAL | `GrueCommandTests` y prueba manual con `GO UP` en Archive. El juego mostró el mensaje de derrota y volvió a PowerShell. | La derrota por el Grue está comprobada. Otras causas de derrota quedan para más adelante. |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt(). Las pruebas manuales con `GO UP`, `DROP MICROPHONE` e `INVENTORY` en Archive mostraron una narración distinta para cada comando, seguida del mensaje de derrota. | Los tres casos se comprobaron en partidas separadas. |

## Lección 4

| Requisito | Estado | Evidencia | Notas |
| --- | --- | --- | --- |
| AGB-FR-001–004 | PARTIAL | `CommandDispatchTests` y la prueba manual confirmaron que `GO EAST` lleva a Gallery y `GO NORTH` lleva a Archive. | Las puertas y los pasos bloqueados quedan para más adelante. |
| AGB-FR-005–006 | PARTIAL | Archive ocultó su contenido y `GO SOUTH` permitió volver a Gallery. En el depurador, `TAKE BRASS TOKEN` activó al Grue. La ficha seguía en Archive y el inventario estaba vacío tanto al entrar en la rama del Grue como justo antes de `break;`. | Quedan pendientes los casos relacionados con la lámpara y la pérdida de luz. |
| AGB-FR-008–011 y AGB-RULE-001–003 | VERIFIED | `CommandDispatchTests` confirmó que `TAKE` transfiere el objeto original al inventario. En la prueba manual, `INVENTORY` mostró `Old Coin` y `LOOK` confirmó que `DROP OLD COIN` la devolvió a Gallery. | Verificado con los objetos disponibles en esta lección. |
| AGB-FR-024 | PARTIAL | `GrueCommandTests` y las pruebas manuales confirmaron que el Grue muestra el mensaje de derrota y termina la partida. | Se verificó la derrota por el Grue. |
| AGB-FR-025 | VERIFIED | En la prueba manual, `QUIT` mostró `You leave the dungeon.` y devolvió el control a PowerShell. | Salida voluntaria verificada. |
| AGB-NFR-001–003 | PARTIAL | En Archive, `LOOK EXTRA` mostró `LOOK takes no arguments.`. Una prueba automatizada confirmó que `FLY NORTH` se rechaza y permite retirarse con `GO SOUTH`. | Evidencia del conjunto actual de comandos. |
| AGB-NFR-006 | VERIFIED | `ICommand.DescribeInterruptedAttempt()` proporciona la narración de cada comando. `GrueCommandTests` verificó los casos de `GO`, `INVENTORY` y `TAKE`. También comprobé `LOOK` manualmente. | Los intentos interrumpidos muestran su propia narración antes del mensaje de derrota. |
| AGB-NFR-005 | VERIFIED | `dotnet build` compiló correctamente y `dotnet test` reportó 19 pruebas aprobadas, 0 fallidas y 0 omitidas. | Incluye las 4 pruebas nuevas de esta lección. |

## Lección 5

| Requisito | Estado | Evidencia | Notas |
| --- | --- | --- | --- |
| AGB-FR-002, AGB-FR-005 | VERIFIED | En Archive sin luz apareció el aviso de oscuridad. Con la lámpara encendida, `GO NORTH` y `LOOK` mostraron la descripción y el Brass Token. | `HasLight` y `ShowRoom(Player)` consideran la luz de la lámpara en el inventario y en el suelo. |
| AGB-FR-006 | VERIFIED | En Archive oscuro, `USE OLD COIN` y `USE MICROPHONE` provocaron la derrota. `USE` sin nombre mostró el aviso de sintaxis. También se comprobó la reactivación de la lámpara y la retirada con `GO SOUTH` después de apagarla. | `GrueCommandTests` cubre la prioridad del Grue y las excepciones de retirada y reactivación. |
| AGB-FR-007 | VERIFIED | `USE LAMP` encendió y apagó la lámpara. Tras soltarla encendida en Archive, `LOOK` mostró `Brass Token, Lamp` y `TAKE LAMP` permitió recuperarla. | `LampTests` comprueba el estado inicial y la iluminación cuando se suelta la lámpara. |
| AGB-FR-008–011, AGB-RULE-001–003 | VERIFIED | `LampTests` verificó que `TAKE` y `DROP` conservan la misma instancia y su estado. La prueba manual con Copper Ring confirmó su traslado entre Gallery y el inventario. | Verificado con los objetos de esta lección. |
| AGB-FR-012–013, AGB-RULE-004–005 | PARTIAL | `USE LAMP` falló antes de recoger la lámpara. En Gallery, `USE OLD COIN` mostró `You cannot use the Old Coin.` | Se verificó el uso de la lámpara. Los efectos de otros tipos de objetos quedan pendientes. |
| AGB-NFR-002–003, AGB-NFR-006 | PARTIAL | El inicio, la entrada vacía y `JUMP` mostraron la ayuda con `USE <item name>`. También se comprobó el aviso de sintaxis y la narración del Grue al interrumpir `USE`. | Evidencia de los comandos y resultados cubiertos en esta lección. |
| AGB-NFR-005 | PARTIAL | `dotnet build` compiló correctamente. `dotnet test` reportó 28 pruebas aprobadas, 0 fallidas y 0 omitidas. `dotnet run` permitió completar las pruebas manuales. | La entrega final del repositorio se verifica al terminar el proyecto. |

## Lección 6 — Puertas, llaves y cerraduras

**Pruebas automatizadas:** `dotnet test` completó 37 pruebas con 0 fallidas.

| Requisito | Implementación | Evidencia | Estado |
| --- | --- | --- | --- |
| AGB-FR-001–004 — Conexiones y movimiento | `Room.AttachDoor`, `Player.TryMove` y conexión Gallery–Storage | Las pruebas automatizadas aprobaron el bloqueo del paso con la puerta cerrada. En la primera partida, `GO EAST` llegó a Storage y `GO WEST` regresó a Gallery una vez abierta la puerta. | VERIFIED |
| AGB-FR-014–016 — Cerradura, llave y apertura | `Door.TryOpen` y `OpenCommand` | `OPEN IRON DOOR` abrió la puerta con la llave compatible. `INVENTORY` confirmó que `Iron Key` seguía en el inventario. Al regresar a Gallery, repetir `OPEN IRON DOOR` indicó que ya estaba abierta. El cofre queda pendiente. | PARTIAL |
| AGB-RULE-003 — Persistencia del estado | Una instancia de `Door` compartida entre Gallery y Storage | La primera partida mostró `WEST door: Iron Door (open)` en Storage y `EAST door: Iron Door (open)` al volver a Gallery. | VERIFIED |
| AGB-FR-005–007 — Visibilidad, lámpara y Grue | `ShowRoom`, `HasLight` y validación de comandos en `Program.Main` | Con luz se vieron los objetos de Archive. Sin luz, el contenido quedó oculto, `OPEN` sin nombre mostró la ayuda y `GO SOUTH` permitió la retirada. La precedencia del Grue pasó en las pruebas automatizadas. En la tercera partida, OPEN IRON DOOR en Archive sin luz desencadenó la derrota por el Grue antes de mostrar una respuesta sobre la puerta. | VERIFIED |

## Lesson 07 — Levers and World-State

Automated verification: `dotnet test` passed all 45 tests, with 0 failures and 0 skipped.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-017 | `Lever`, `Room.PlaceLever`, `InteractCommand` | Automated tests passed. In manual play, `INTERACT LEVER` opened the passage, and repeating it reported that the passage was already open. | VERIFIED | Covers the Lever interaction introduced in Lesson 07. |
| AGB-FR-001–004 | Workshop, `Room.Connect`, existing `GO` | Automated tests verified the initially missing exit. Manual play confirmed `GO NORTH` from Storage and `GO SOUTH` from Workshop. | VERIFIED | The Iron Door remained open after activation. |
| AGB-FR-002; AGB-FR-005 | `ShowRoom(Player)` | Automated checks passed for room visibility and Lever status. In Storage, `LOOK` showed `Mechanism: Lever (activated)`. | VERIFIED | The mechanism is displayed when the room is visible. |
| AGB-FR-006; AGB-NFR-006 | Central Grue check and `InteractCommand` narration | The automated Archive test passed for malformed input and both well-formed targets. | VERIFIED | Manual Archive scenarios passed. |
| AGB-RULE-001; AGB-RULE-003 | `Room.Levers`, `FindLever`, derived `IsActivated` | Automated tests verified local placement and reciprocal room references. Manual play confirmed the passage stayed open after leaving and returning to Storage. | VERIFIED | The Lever stayed outside the inventory. |
| AGB-RULE-004; AGB-NFR-002–003 | `INTERACT` syntax validation and unsupported-target feedback | Automated tests passed. In Entrance, `INTERACT` requested an object name, and the game rejected `INTERACT LEVER` and `INTERACT MICROPHONE`. | PARTIAL | Evidence covers the `INTERACT` cases introduced in this lesson. |
| AGB-NFR-005 | Solution, xUnit project, and console game | `dotnet test` built the solution and passed all 45 tests. `dotnet run --project src/AdventureGame` launched the game. | PARTIAL | Final repository delivery is a course-end requirement. |

## Lección 08 — Goblins

**Verificación:** `dotnet build` completó correctamente. `dotnet test` reportó 56 pruebas aprobadas, 0 fallidas y 0 omitidas. Se completaron cinco escenarios manuales.

| Requisito | Implementación | Evidencia de verificación | Estado |
| --- | --- | --- | --- |
| AGB-FR-018 | `Room.Goblins` y `PlaceGoblin` registran al Goblin en Workshop. | Las pruebas verificaron el registro y el rechazo de colocaciones inválidas. En Workshop se mostró `Creature: Goblin`. | PARCIAL. Esta lección incorpora Goblins. |
| AGB-FR-019 | `Goblin.GuardedDirection` y `Room.FindGuard` limitan el encuentro a la salida EAST de Workshop. | Las pruebas verificaron que un Goblin sin registrar no ataca. En la partida manual, `LOOK`, `INVENTORY` y `GO SOUTH` funcionaron sin provocar un ataque. | PARCIAL. Quitar al guardia queda para la lección del arma. |
| AGB-FR-020 | `Player.ReceiveGoblinAttack` cambia la salud de Healthy a Wounded y luego a Defeated. | El primer `GO EAST` hirió al jugador y el segundo lo derrotó. Las pruebas comprobaron que `CurrentRoom` y `ReturnDirection` se conservaron en ambos intentos. | PARCIAL. El paso tras derrotar al Goblin se verificará en la lección del arma. |
| AGB-FR-003–004 | `Player.TryMove` comprueba la salida, la puerta y el guardia antes de actualizar el movimiento. | Los dos intentos hacia EAST dejaron al jugador en Workshop. En otra partida, `GO SOUTH` permitió retirarse a Storage después de la primera herida. | VERIFICADO PARA LA LECCIÓN 08 |
| AGB-FR-024 | `Program` termina la partida al detectar `Player.IsDefeated`. | Tanto el segundo ataque del Goblin como el ataque del Grue devolvieron el control a PowerShell. | VERIFICADO PARA LA LECCIÓN 08 |
| AGB-FR-005–006, AGB-NFR-006 | `ShowRoom(Player)` muestra las criaturas cuando hay luz. El Grue se evalúa antes de ejecutar el comando. | Una prueba automatizada confirmó que el Goblin se oculta en oscuridad. En Archive, el Grue interrumpió un intento inseguro y `GO SOUTH` permitió la retirada segura en otra partida. | VERIFICADO PARA LA LECCIÓN 08 |
| AGB-RULE-003, AGB-NFR-002–003 | `Player.Health` conserva la condición y el encuentro reporta la herida o la derrota. | La prueba de retirada confirmó que el jugador sigue Wounded. En la partida manual, `LOOK` y `QUIT` funcionaron después de retirarse a Storage. | PARCIAL. Se verificó el comportamiento de esta lección. |
| AGB-NFR-005 | La solución incluye el juego y sus pruebas automatizadas. | Se ejecutaron `dotnet build`, `dotnet test` y `dotnet run --project src/AdventureGame`. | PARCIAL. La entrega final del repositorio queda pendiente. |

## Lesson 09 — Potions and Weapons

`dotnet build` succeeded. `dotnet test` passed all 67 tests, with 0 failures and 0 skipped.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-012 | `UseCommand`, `Player.FindItem`, `Item.TryUse` | Automated tests verified `USE <object> [ON <target>]`. In Gallery, `USE OLD COIN` reported that the coin could not be used and `USE MICROPHONE` reported that the item was not carried. | VERIFIED | USE selects a carried item. |
| AGB-FR-013 | `Lamp.TryUse`, `Potion.TryUse`, `Player.TryRecoverWithPotion`, `Weapon.TryUse` | In Archive, the Lamp switched off and restored light when switched back on. In Workshop, Potion healed a Wounded player and disappeared from inventory. In a separate run, a Healthy player kept the Potion. Weapon defeated the Goblin and stayed in inventory. | VERIFIED | Potion is consumed only when it heals the player. |
| AGB-FR-020 | `Weapon.TryUse`, `Room.RemoveGoblin`, `Room.FindGuard` | After defeating the Goblin, `GO EAST` entered Inner Hall. In a separate run, a repeat attack reported no matching Goblin and `LOOK` showed Workshop without it. | VERIFIED | The existing east exit became passable. |
| AGB-FR-006; AGB-FR-007 | Grue check in `Program.Main`, `Lamp.TryUse` | In unlit Archive, `USE POTION` triggered the Grue before any inventory message. In a separate run, `USE LAMP` safely restored light and `LOOK` displayed Archive. | VERIFIED | Covers the darkness rule and the Lamp exception. |
| AGB-FR-009–011; AGB-RULE-001–005 | Room item placement, Player inventory, `Item.TryUse` overrides | Manual play confirmed Weapon starts in Storage and Potion in Workshop. Automated tests covered item identity, Potion consumption, Weapon retention, and Goblin removal. | VERIFIED | Evidence covers the items and behaviors introduced in Lesson 09. |
| AGB-NFR-002–004 | USE feedback and repeatable test scenarios | Automated and manual runs covered successful, rejected, and interrupted uses. | PARTIAL | The full demonstration includes Treasure and Victory in a later lesson. |
| AGB-NFR-005 | Solution build and xUnit suite | `dotnet build` succeeded and `dotnet test` passed all 67 tests. | PARTIAL | Build verified for this checkpoint. Final repository verification remains pending. |

## Lección 10 — Treasure Chests and Victory

| Requisito | Comportamiento verificado | Evidencia observada | Estado |
| --- | --- | --- | --- |
| AGB-FR-021 | El cofre empieza cerrado con el tesoro dentro. | Al llegar a Inner Hall, `LOOK` mostró `Items: Chest Key` y `Container: Treasure Chest (locked)`. `TreasureChestTests` comprobó que el cofre contenía la instancia de Treasure. | VERIFICADO |
| AGB-FR-022 | La llave compatible permite abrir el cofre y liberar el tesoro una sola vez. | El primer `OPEN TREASURE CHEST` pidió la llave y `TAKE TREASURE` falló. Al recoger `Chest Key`, `OPEN TREASURE CHEST` liberó el tesoro. El siguiente `OPEN` indicó `already open`, `LOOK` mostró un solo Treasure e `INVENTORY` todavía mostró Chest Key. | VERIFICADO |
| AGB-FR-023 | Recoger el tesoro activa la victoria y termina la partida. | Después de abrir el cofre, el juego siguió aceptando `LOOK` e `INVENTORY`. Al ejecutar `TAKE TREASURE`, mostró `You recovered the Treasure. Victory!` y regresó a PowerShell. | VERIFICADO |

### Evidencia de ejecución

- `dotnet build` — compilación exitosa.
- `dotnet test` — 75 aprobadas, 0 fallidas y 0 omitidas.
- Partida manual — el Goblin hirió al jugador y lo detuvo en Workshop. La poción restauró su salud, el arma derrotó al Goblin y el jugador pudo entrar en Inner Hall y completar la ruta de victoria.
- Grue en Archive — `OPEN TREASURE CHEST` provocó la derrota y devolvió el control a PowerShell.
- OPEN incompleto en Archive — `OPEN` pidió un nombre de objeto, `GO SOUTH` permitió regresar a Gallery en la oscuridad y `QUIT` cerró la partida normalmente.
- Reactivación de la lámpara en Archive — `USE LAMP` apagó la lámpara y un segundo `USE LAMP` volvió a encenderla. `GO SOUTH` permitió regresar a Gallery.
- Movimiento inválido en Entrance — `GO NORTH` indicó que no había salida al norte. El jugador permaneció en Entrance y `QUIT` cerró la partida.
- Transferencia de inventario — `TAKE OLD COIN` movió la moneda al inventario. Después de `DROP OLD COIN`, `LOOK` volvió a mostrarla entre los objetos de Gallery.
- Derrota por Goblin — El primer `GO EAST` desde Workshop hirió al jugador y lo dejó en la sala. El segundo provocó la derrota y devolvió el control a PowerShell.
- Salida con el cofre abierto — `LOOK` mostró Treasure en Inner Hall. `QUIT` cerró la partida sin activar la victoria.
- Salida directa — `QUIT` desde Entrance mostró `You leave the dungeon.` y devolvió el control a PowerShell.