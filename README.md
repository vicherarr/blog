# Portafolio Profesional — Backend .NET & Mobile Architect

Monorepo para un portafolio personal con API en ASP.NET Core 8 y frontend Angular 17 SSR.

## Árbol principal
```
/ (monorepo)
 ├─ src/
 │   ├─ Api/Portfolio.Api               # API ASP.NET Core + Identity + Redis + EF Core
 │   ├─ Api/Portfolio.Api.Tests         # Pruebas xUnit
 │   ├─ Web/portfolio-web               # Angular 17 Universal + Tailwind
 │   ├─ Shared/Portfolio.Contracts      # DTOs compartidos
 │   └─ Scripts/                        # utilidades (pendiente)
 ├─ infra/docker                        # Dockerfiles API/Web
 ├─ .github/workflows                   # CI GitHub Actions
 ├─ docs/                               # Arquitectura y copy
 └─ docker-compose.yml
```

## Backend
- ASP.NET Core 8, C# 12, Serilog, Identity (JWT + cookies admin).
- EF Core + SQL Server, migración inicial `20240101000000_Initial`.
- Cache Redis para listados, Markdown → HTML con sanitizado.
- Seed automático con proyectos backend (.NET), KMP y MAUI; usuario Owner `admin@portfolio.dev` / `Admin123!`.
- Endpoints: `/api/projects`, `/api/posts`, `/api/talks`, `/api/testimonials`, `/api/skills`, `/api/timeline`, `/api/search`, `/api/contact`.

### Ejecutar local
```bash
cd src/Api/Portfolio.Api
# variables en appsettings.Development.json
# migración + seed
# requiere dotnet-tools instalados
# dotnet ef database update
```

## Frontend
- Angular 17 + Universal, Tailwind + Angular Material, animaciones suaves (prefers-reduced-motion friendly).
- Páginas: Home, About, Expertise, Projects (detalle), Talks, Testimonials, Blog (detalle), Contact, Privacy, Admin.
- Componentes hero, matrices de skills, métricas, testimonios, galería con `ngOptimizedImage`, etc.
- Servicios SEO (meta, OG, JSON-LD), Analytics stub, modo oscuro persistente.

### Desarrollo SSR
```bash
cd src/Web/portfolio-web
npm install
npm run dev:ssr
```

## Docker
```bash
docker-compose up --build
```
Servicios: SQL Server, Redis, API (`:5000`), Web SSR (`:4200`).

## CI/CD
Workflow `ci.yml` ejecuta restore/test .NET, lint/test Angular, build SSR y Docker build, listo para desplegar en Azure App Service/Container Apps.

## Variables de entorno clave
- `ConnectionStrings__Sql`
- `ConnectionStrings__Redis`
- `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`
- `BlobStorage__ConnectionString`
- `BlobStorage__ContainerName`
- `Serilog__MinimumLevel`

## Comandos útiles
- `dotnet test Portfolio.sln`
- `npm run test -- --watch=false` (Angular)
- `npm run e2e` (Playwright, pendiente de definir)

## Seguridad & SEO
- CSP estricto, HSTS, rate limiting en contacto.
- SSR, meta tags dinámicos, manifest y Service Worker.
- JSON-LD (agregar en servicios SEO para Person/WebSite/Project/Post).
