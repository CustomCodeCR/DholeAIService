## [5.0.4] - 2026-12-15

- Align component and native build metadata with coordinated Dhole 7.9.5 recovery; preserve existing application behavior and require CI/staging before production promotion.

## [5.0.3] - 2026-12-14

- Add functional worker readiness from real outbox and Redis consumer processing cycles and existing native health checks; publish a bounded local snapshot without exposing network ports. CI and staging pending.

## [5.0.2] - 2026-12-13

- Align HTTP/1 and HTTP/2 request header limits with the bounded 128 KiB granular JWT budget used by Gateway and Auth. Retain all existing authorization, realtime and request body limits. CI/staging pending.

## [5.0.1] - 2026-12-13 (reconciliation candidate)

- Preserve master freshness, hosted exact-image build, host lease and deployment SLO; retain candidate environment preparation, granular queue and document authorization, and machine credential separation. CI and coordinated staging pending.

## [5.0.0] - 2026-12-13 (breaking candidate batch 93)

- Separate nine connection, model, profile and prompt-template read routes. Preserve handlers and mutation policies; migrate legacy grants once in Auth. CI/staging and token refresh required.

## [4.0.0] - 2026-12-13 (breaking candidate batch 92)

- Separate 17 active AI execution, queue, maintenance and logistics REST permissions. Preserve handlers and gRPC/event contracts. Existing grants migrate in Auth; refresh JWTs and validate consumers in staging before promotion.

## [3.0.0] - 2026-12-13 (breaking candidate batch 91)

- Authenticate AI email payload, reconciliation and health requests using independent DataExtraction credentials. Disable redirects and canonicalize payload routes. Explicit credentials and coordinated CI/staging required.

## [2.0.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 44: breaking authorization for the AI internal route inventory; require the dedicated machine capability and retain explicit authentication. Preserve AI execution, model/provider, queue, file, gRPC and realtime contracts. Coordinated Gateway CI and authenticated staging pending; reconcile master-only changes before production promotion.

## [1.9.4] - 2026-12-01

- Selectively backport hosted exact-image builds, verified artifact download with retry, host lease, dedicated runner and SLO telemetry. Preserve existing master freshness and runtime gates.

## [1.9.3] - 2026-12-01

- Offload pricing integrity tests and exact image builds to GitHub-hosted CI; verify image artifact checksums and commit tags before staging deployment. Preserve deployment gates.

## [1.9.2] - 2026-12-01

- Route staging/production jobs to dedicated runner pools, coordinate shared host deployment leases and remove per-deploy image pruning. Preserve health checks, migrations and runtime contracts.

## [1.9.1] - 2026-12-01

- Use persistent local base-image and BuildKit cache on automatic staging deployments; refresh upstream base images on manual runs. Bound infrastructure clone and pre-deployment image builds, preserve existing tests and migration checks, and record end-to-end 300-second SLO including runner queue when available.

## [1.9.0] - 2026-11-16 (Inventario protegido para API Manager)

- MINOR DH-20261116-API-ROUTES-DEFAULTS-165: expone catálogo runtime de rutas por JWT con integrations.thirdparty.manage; no publica ni habilita operaciones externas.
- Conserva scopes, permisos, seguridad e inventario realtime; oculta endpoints internos y credenciales.

## [1.8.1] - 2026-11-15 (Optimización de despliegue y protección de releases)

- PATCH DH-20261115-DEPLOY-FASTPATH-146: separa las pruebas del PR del despliegue a producción, omite revisiones master obsoletas antes de ocupar el runner self-hosted y conserva las validaciones de versión y de regresión en CI.
- Reutiliza las capas Docker locales sin forzar la consulta de la imagen base en cada build; límite de ejecución de despliegue y diagnóstico preservado. Ecosistema 1.60.1.

## [1.8.0] - 2026-11-15 (Centro de colas operacional)

- MINOR: Añade endpoint de búsqueda y paginación completa para trabajos IA (incluidos completados), correlación, intentos, errores, lease y fechas; conserva acciones existentes de reintentar/retirar y el modelo Ollama actual.
- Dhole global 1.60.0, release DH-20261115-QUEUE-CONTROL-145. Staging y CI requeridos; sin autorización nueva de producción.

## [1.7.0] - 2026-11-15 (CPU document evidence candidate)

- MINOR: clasificador conservador de BL/HBL/MBL, AWB, carta porte, factura, packing list y manifiestos para limitar a una sola revisión breve su paso por el flujo de tarifarios cuando no contienen ofertas de tarifas.
- Evita interpretar valores declarados, importes comerciales y términos freight prepaid/collect como costos de cotizaciones; conserva el mismo modelo Qwen/Ollama y la extracción de correos vigente.
- Reduce slots AI simultáneos por defecto a 2 y presupuesto por ciclo a 16 para no saturar servidores sin GPU; mantiene la cola y la idempotencia existentes.
- Candidato global Dhole 1.59.0 (DH-20261115-CPU-DOC-EVIDENCE-144); pendiente de CI, staging y actualización coordinada del manifiesto.

## [1.6.0] - 2026-11-14 (API Manager discovery)

- MINOR: inventario de rutas IA en runtime autenticado con scope integrations.thirdparty.manage; sin permitir ejecutar ni exponer endpoints automáticamente.
- Global Dhole 1.56.0, mantiene API de IA y realtime.

# Changelog

## [1.5.0] - 2026-11-09 (NotificationsHub universal realtime pilot; candidate)

- MINOR: Retain existing service-owned domain mutation, REST permission and Outbox contracts while moving universal realtime fanout to NotificationsHub.
- Ecosystem candidate 1.14.0 / 16 Dhole repositories, release `rt-20261107-01` in isolated branch `feature/rt-notificationshub-20261109-01`.
- Staging deployment, operational audit and final integration remain pending. Production flags OFF.


## [1.4.6] - 2026-11-08 (Dhole realtime coordinated hardening)

- PATCH 1.13.15 ecosystem release alignment with F2/F6 AOF read-only checks and F10 branch-preservation fix. Service candidate unchanged; realtime flags OFF and gates F6–F10 not formally approved.



## [1.4.5] - 2026-11-08 (F9 review candidate)

- PATCH SemVer global 1.13.14 para excepción F3 en revisión de F9. Mantiene gates formales, flags OFF y prohibición de despliegue hasta verificar staging y durabilidad.



## [1.4.4] - 2026-11-08 (candidato F3)

- Sincronización PATCH de la versión global 1.13.13 correspondiente al ensayo WSS/Traefik de DholeApiGateway; sin nuevas modificaciones funcionales ni despliegue.



## [1.4.3] - 2026-11-08 (F6/F9 staging-audit candidate)

- Sincroniza Dhole Realtime `rt-20261107-01` a versión global `1.13.12` tras incorporar auditoría real de persistencia en staging. PATCH 1.4.2 → 1.4.3; no modifica rutas, eventos, datos, contratos REST ni flags. No se fusiona hasta completar gates formales.



## [1.4.2] - 2026-11-08 (candidato F9, sin publicar)

- Sincroniza release global `rt-20261107-01` a `1.13.11` tras resolver los hallazgos de CI de Config, Reports y Gateway. Bump PATCH de DholeAIService `1.4.1` a `1.4.2`, sin modificar REST, eventos, precios ni datos; flags realtime OFF y PR F9 aún DRAFT.



## [1.4.1] - 2026-11-08 (candidato F9, sin publicación)

- Sincroniza metadatos de versión global del batch Dhole Realtime `rt-20261107-01` a `1.13.10`; actualización PATCH independiente de DholeAIService `1.4.0` → `1.4.1`. No cambia contratos REST, datos, lógica de negocio ni flags; requiere gates F0–F8 y CI de SHA final antes de merge.


- F6.11 (candidato): GET autorizado `realtime-access/emailjob/{id}` devuelve snapshot mínimo de estado, intentos y fechas, sin payload, correo, resultado del modelo ni credenciales; ACL de `ExecutionView` preservada.


## [1.4.0] - 2026-11-08 (candidato F6.11, sin publicar)

- F6.11: productores realtime transaccionales para ejecuciones y trabajos de análisis IA, reutilizando Outbox existente del servicio y un Redis Stream independiente.
- Los mensajes incluyen únicamente identificador del recurso, tipo de cambio, versión-hint y trazabilidad mínima, nunca correos, documentos, prompts, respuestas, URLs privadas ni credenciales.
- El consumidor debe reconciliar mediante REST autorizado, especialmente al comparar eventos originados por réplicas distintas. Cuatro flags de batch OFF por defecto.
- Componente 1.3.9 → 1.4.0; ecosistema propuesto 1.13.0. No se ha promovido develop/master ni desplegado.


## [1.3.9] - 2026-11-06

- Cancela automáticamente trabajos Pending, RetryScheduled y Processing vinculados a correos recibidos originalmente en octubre de 2026, incluso si el trabajo AI se creó en noviembre.
- Consulta la fecha original en DataExtraction y usa la zona horaria de Costa Rica; conserva correos de noviembre, resultados completados y auditoría.
- Aborta ejecuciones activas cuando pierden el lease y bloquea la publicación tardía de resultados para trabajos cancelados.
- Pruebas de límites de octubre, retención de noviembre y cancelación de trabajos en proceso.
- Ecosistema Dhole 1.3.12, release DH-20261106-OCTOBER-EMAIL-AI-QUEUE-014.


## [1.3.8] - 2026-11-06

- Distingue ejecución de modelo completada con revisión posterior de un fallo real de inferencia en el estado operativo.
- Expone DisplayStatus=CompletedWithReview en trabajos afectados, manteniendo intactos Status/ErrorCode para recuperación y auditoría.
- Separa los contadores globales de Requiere revisión y Fallidos, con pruebas unitarias de clasificación.
- Ecosistema Dhole 1.3.11, release DH-20261106-AI-COMPLETED-REVIEW-013.


## [1.3.7] - 2026-11-06

- Conciliación en lotes de hasta 250 solicitudes AI con el estado real del correo en DataExtraction; cancela trabajos eliminados, archivados o ya cerrados antes de consumir Ollama.
- Conserva ejecuciones exitosas, auditoría, recuperación de leases y reintentos válidos; no clasifica los cierres esperados como fallos del modelo.
- Pruebas unitarias para cancelación idempotente y protección de resultados completados.
- La acción manual Retirar ahora deja el trabajo como Cancelled en vez de inflar el contador de Failed.
- Ecosistema Dhole 1.3.10, release DH-20261106-AI-SOURCE-RECONCILE-012.



## [1.3.6] - 2026-11-06

- Cierra solicitudes AI antiguas en estado Pending/RetryScheduled sin invocar Ollama ni borrar filas históricas.
- Reconoce HTTP 410 de DataExtraction en correos anteriores al mes actual y usa el estado Cancelled en vez de Failed.
- Evita reintentos y eventos fallidos para extracciones archivadas, conservando jobs completados.
- Ecosistema Dhole 1.3.9, release DH-20261106-HISTORICAL-CLOSE-011.



## [1.3.5] - 2026-11-06

- Reduce la salida de Qwen: filas tarifarias JSON omiten columnas sin dato en lugar de repetir 22 campos null por tarifa.
- Envía las 22 claves válidas y el contrato de salida directamente en el prompt, imprescindible al usar Ollama format=json sin gramática completa.
- Mantiene normalización y validaciones de importes, equipos y rutas; no trunca filas ni cambia el número máximo de fragmentos.
- Release del ecosistema Dhole 1.3.8 DH-20261106-AI-THROUGHPUT-010.



## [1.3.4] - 2026-11-06

- Mantiene Qwen 3.5 residente 15 minutos en trabajos estructurados para evitar recargas por cada correo.
- Utiliza modo JSON ligero para Qwen 3.5 y conserva validación de contenido y extracción normalizada en Dhole.
- Evita el coste repetido de gramáticas JSON complejas que causa timeouts y respuestas inválidas, sin eliminar control de concurrencia.
- Ecosistema Dhole 1.3.7, release DH-20261106-AI-RELIABILITY-009.



## [1.3.3] - 2026-11-06

- Recupera solicitudes AI en cola con resultados anteriores del mismo correo, adjunto y hash; republica el evento de finalización de forma transaccional sin reenviar al modelo.
- Limita la simultaneidad de Ollama a 2 y el batch a 16 para reducir saturación; espacía reintentos y mantiene recuperación de leases.
- Ecosistema Dhole 1.3.4, release DH-20261106-EMAIL-QUEUE-001.



## [1.3.2] - 2026-11-05

- Evita borrar ramas remotas desde el despliegue AI; las ramas de trabajo y release permanecen intactas.
- Añade reintentos de clonación frente a errores transitorios de DNS en staging y producción.


## [1.3.1] - 2026-11-05

- Habilita despliegue automático del servicio de IA en cada push a master; elimina el job skipped por autorización manual.
- Conserva staging en develop y verifica versión SemVer del release.


## [1.3.0] - 2026-11-05

- Procesamiento de hasta 32 análisis de correo por lote, cuatro slots aislados.
- Detección de trabajos antiguos por edad y métricas de rendimiento horario.
- Timeout acotado de Ollama y recuperación de ejecuciones huérfanas.
- Pruebas de presupuesto y reparto de lotes.


## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
