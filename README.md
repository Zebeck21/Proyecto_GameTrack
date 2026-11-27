# GameTrack (KATANA PLAYLOG)

Aplicación de escritorio en **WPF (C#)** para llevar el seguimiento de tu biblioteca de videojuegos: catálogo, estado de cada juego, horas jugadas, puntuaciones y estadísticas. Los datos se guardan en **Firebase Realtime Database** y el acceso se controla con **Firebase Authentication**.

Proyecto de la asignatura **Interfaces** (2º DAM), realizado en pareja por **Héctor** y **Jaime**.

## Funcionalidades

- [x] Inicio de sesión con correo y contraseña (Firebase Authentication).
- [x] Renovación automática del token cuando caduca.
- [x] Catálogo de juegos con carátulas (carpeta local `Imagenes-Covers`).
- [x] Mi biblioteca: alta, modificación y baja de juegos, con estado, puntuación (1-10) y horas jugadas.
- [x] Filtro de la biblioteca por estado (pendiente / en curso / completado).
- [x] Estadísticas del usuario (juegos obtenidos, completados, en curso y horas jugadas).
- [ ] Registrar partida (sesiones de juego).
- [ ] Puntuar un juego con escritura condicional (media del catálogo).

> Marca como hechas (`[x]`) las funcionalidades que estén terminadas en la entrega.

## Tecnologías

- C# / .NET 10 con WPF (XAML)
- Firebase Realtime Database (API REST con `HttpClient` y JSON)
- Firebase Authentication (email y contraseña)
- Git y GitHub (issues, ramas y pull requests)

## Estructura del proyecto

```
VistaPreliminar/
├── Models/        Juego, EntradaBiblioteca, ItemBiblioteca, Sesion
├── Services/      Config, Session, AuthService, FirebaseService,
│                  JuegoService, BibliotecaService, CaratulaService
├── Imagenes-Covers/   Carátulas de los juegos (se copian a la carpeta de salida)
├── LoginWindow.xaml(.cs)
├── MainWindow.xaml(.cs)
└── MainWindow.Biblioteca.cs
```

## Configuración (importante)

Por seguridad, la clave de la API y la URL de la base de datos **no están en el repositorio**. El archivo `appsettings.json` está en `.gitignore`.

1. Crea un archivo `appsettings.json` en la carpeta del proyecto (`VistaPreliminar`) con este contenido:

   ```json
   {
     "ApiKey": "TU_API_KEY_DE_FIREBASE",
     "DatabaseUrl": "https://TU-PROYECTO-default-rtdb.firebaseio.com"
   }
   ```

2. Encontrarás los valores en la consola de Firebase:
   - **ApiKey**: Configuración del proyecto → Tus apps → app web (Web API Key).
   - **DatabaseUrl**: Realtime Database → URL de la base de datos.

3. El archivo se copia automáticamente a la carpeta de salida al compilar.

## Cómo ejecutarlo

1. Clona el repositorio.
2. Abre la solución con Visual Studio (con la carga de trabajo de escritorio de .NET).
3. Crea el `appsettings.json` como se explica arriba.
4. Compila y ejecuta con F5.
5. Inicia sesión con una de las cuentas de prueba (las credenciales se entregan al profesor por separado, no se publican aquí).

## Base de datos y seguridad

- Estructura de datos: [`esquema.md`](esquema.md)
- Reglas de seguridad: [`database.rules.json`](database.rules.json)
- Datos de prueba: [`datos-prueba.json`](datos-prueba.json)

Resumen del modelo:

| Nodo | Contenido | Acceso |
|------|-----------|--------|
| `/juegos` | Catálogo de videojuegos | Lectura para usuarios autenticados |
| `/usuarios/{uid}/biblioteca` | Juegos del usuario (clave = id del juego) | Solo su propietario |
| `/usuarios/{uid}/sesiones` | Sesiones de juego | Solo su propietario |
| `/resenas` | Reseñas | Lectura autenticada, escritura solo del propio autor |

Las reglas validan los datos: estados permitidos (`pendiente`, `en curso`, `completado`), puntuación de 1 a 10, horas no negativas y fechas con formato `dd-mm-aaaa`. Cada usuario solo puede leer y escribir sus propios datos; un acceso no permitido devuelve un error 401 que la aplicación muestra como «Acceso denegado».

Operaciones usadas contra Firebase: `GET`, `POST`, `PATCH` y `DELETE`, además de actualizaciones **multipath** (por ejemplo, al eliminar un juego de la biblioteca se borran a la vez sus sesiones).

## Flujo de trabajo con Git

- Rama principal: `main`.
- Cada tarea parte de una **issue**, se desarrolla en su propia rama (`feature/...`) y se integra mediante **pull request** revisada por el otro miembro de la pareja.
- Nunca se suben claves, contraseñas ni `appsettings.json`.

## Autores

- Héctor
- Jaime
