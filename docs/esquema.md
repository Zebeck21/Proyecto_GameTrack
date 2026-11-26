# Esquema de la base de datos de GameTrack

GameTrack guarda sus datos en una **Firebase Realtime Database**, que organiza la información como un árbol JSON. Este documento describe cada nodo, qué información guarda y cómo se relaciona con los demás.

## Árbol JSON

```
/juegos
  /{juegoId}
     titulo, genero, plataforma, anio, desarrollador
     caratulaUrl, descripcion, destacado
     sumaPuntos, numVotos

/usuarios
  /{uid}
     /perfil
        nombre, fechaAlta
     /biblioteca
        /{juegoId}
           estado, puntuacion, horasTotales, fechaAnadido
     /sesiones
        /{sesionId}
           juegoId, fecha, horas

/resenas
  /{juegoId}
     /{uid}
        texto, autorNombre, fecha
```

## Criterios de diseño

- **Claves estables:** ninguna clave es un nombre visible.
  - `juegoId`: identificador fijo del catálogo (`g001`, `g002`...).
  - `uid`: identificador que asigna Firebase Authentication a cada usuario.
  - `sesionId`: clave generada por Firebase al crear la sesión con POST.
- **Referencias por identificador:** la biblioteca, las sesiones y las reseñas apuntan al juego con su `juegoId`, sin repetir el título.
- **Datos privados agrupados:** todo lo personal de cada usuario cuelga de `/usuarios/{uid}`, que es el único nodo protegido por las reglas de acceso (solo su dueño puede leerlo y escribirlo).
- **Datos públicos separados:** el catálogo y las reseñas están fuera de `/usuarios`, para que cualquier usuario autenticado pueda consultarlos.
- **Fechas:** se guardan como texto en formato `dd-mm-aaaa`.

## Nodo `/juegos/{juegoId}`: catálogo

Catálogo común de videojuegos, con un mínimo de 10 registros de prueba. Lo leen todos los usuarios autenticados.

| Campo | Tipo | Descripción |
|---|---|---|
| `titulo` | texto | Nombre del juego (obligatorio). |
| `genero` | texto | Género, de una lista fija de la aplicación (por ejemplo: Acción, Aventura, RPG, Estrategia, Deportes, Carreras, Simulación, Puzzle, Terror, Plataformas). |
| `plataforma` | texto | Plataforma, de una lista fija de la aplicación (por ejemplo: PC, PlayStation, Xbox, Nintendo Switch, Móvil). |
| `anio` | número | Año de lanzamiento. |
| `desarrollador` | texto | Estudio o empresa que lo desarrolla. |
| `caratulaUrl` | texto | Nombre del archivo de la carátula (por ejemplo `hades-cover.jpg`). La aplicación lo compara con los archivos de la carpeta local `Imagenes-Covers` y, si coincide, muestra esa imagen. La imagen no se guarda en la base de datos. |
| `descripcion` | texto | Breve descripción del juego. |
| `destacado` | booleano | Si aparece en los destacados de la pantalla de inicio. |
| `sumaPuntos` | número | Suma de todas las puntuaciones recibidas. |
| `numVotos` | número | Cantidad de puntuaciones recibidas. La media se calcula como `sumaPuntos / numVotos` y sirve para el ranking de mejor valorados. |

## Nodo `/usuarios/{uid}/perfil`: perfil

Datos básicos de la persona usuaria.

| Campo | Tipo | Descripción |
|---|---|---|
| `nombre` | texto | Nombre que se muestra en la aplicación. |
| `fechaAlta` | texto | Fecha en que se registró. |

## Nodo `/usuarios/{uid}/biblioteca/{juegoId}`: mi biblioteca

Juegos que la persona ha añadido a su biblioteca. La clave es el `juegoId`, de modo que **un mismo juego no puede aparecer dos veces** en la biblioteca de un usuario.

| Campo | Tipo | Descripción |
|---|---|---|
| `estado` | texto | `pendiente`, `en curso` o `completado`. |
| `puntuacion` | número | Nota de 1 a 10. Es opcional y privada. |
| `horasTotales` | número | Suma de las horas de sus sesiones. Se guarda aquí para no recalcularla cada vez. |
| `fechaAnadido` | texto | Fecha en que se añadió a la biblioteca. |

## Nodo `/usuarios/{uid}/sesiones/{sesionId}`: sesiones de juego

Cada vez que la persona juega y lo registra se crea una sesión.

| Campo | Tipo | Descripción |
|---|---|---|
| `juegoId` | texto | Referencia al juego del catálogo. |
| `fecha` | texto | Día en que se jugó. |
| `horas` | número | Horas jugadas, mayor que 0. |

## Nodo `/resenas/{juegoId}/{uid}`: reseñas públicas

Opinión escrita de cada usuario sobre un juego. Hay como máximo **una reseña por usuario y juego**, y solo su autor puede escribirla o modificarla. Cualquier usuario autenticado puede leerlas.

| Campo | Tipo | Descripción |
|---|---|---|
| `texto` | texto | Contenido de la reseña. |
| `autorNombre` | texto | Nombre del autor, copiado aquí porque `/usuarios` es privado y otros usuarios no pueden leerlo. |
| `fecha` | texto | Fecha de publicación. |

## Operaciones que tocan varios nodos

- **Registrar una sesión:** crea el nodo en `/sesiones` y actualiza `horasTotales` en la biblioteca. Se hace en una única actualización *multipath* para que no quede un dato sin el otro.
- **Puntuar un juego:** guarda la `puntuacion` en la biblioteca y actualiza `sumaPuntos` y `numVotos` en el catálogo. Como estos acumulados dependen de su valor anterior, se protegen frente a escrituras simultáneas con **escritura condicional**.

## Datos que no se guardan

La media de puntuación y las estadísticas (horas totales, juegos por estado, etc.) se calculan en la aplicación a partir de los datos anteriores.
