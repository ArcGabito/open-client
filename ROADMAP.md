## 🥇 Fase 1 — MVP

### 1. Gestión de leads (el corazón)
- **CRUD de contactos**: nombre, email, empresa, cargo, teléfono, fuente, notas
- **Importación CSV** (masivo) y **alta manual**
- **Deduplicación** automática (por email/dominio)
- **Etiquetas y segmentos** (para organizar por campaña, sector, etc.)
- **Estados del lead**: nuevo → cualificado → contactado → respondió → reunión → cliente → descartado

### 2. Cualificación con IA
- **Definición de ICP** (Perfil de Cliente Ideal): sector, tamaño, cargo, geografía, palabras clave
- **Scoring automático** (0–100) con justificación del LLM
- **Extracción de señales**: intención, presupuesto, dolor, urgencia
- **Resumen automático** de cada lead en 2–3 líneas

### 3. Outreach (contacto)
- **Generación de mensajes personalizados** con IA (email, LinkedIn, WhatsApp)
- **Plantillas + variables** (`{{nombre}}`, `{{empresa}}`, `{{dolor}}`)
- **Envío por SMTP** (Gmail, Outlook, proveedor propio)
- **Programación de envíos** (horarios, límites diarios, ventanas)
- **Detección de respuestas** vía IMAP (marca automáticamente "respondió")

### 4. Seguimiento (follow-up)
- **Cadencias simples**: ej. día 0 email → día 3 follow-up → día 7 cierre
- **Recordatorios** si no hay respuesta
- **Reactivación** de leads fríos

### 5. CRM básico
- **Pipeline visual** (kanban: Nuevo / Contactado / Reunión / Propuesta / Ganado / Perdido)
- **Timeline de actividad** por contacto (emails, notas, cambios de estado)
- **Notas y tareas** asociadas a leads
- **Dashboard básico**: leads nuevos, tasa de respuesta, deals ganados

### 6. Autenticación y multi-usuario básico
- **Login** (email + contraseña o magic link)
- **1 workspace** por defecto (multi-workspace en Fase 3)
- **Roles simples**: admin / usuario

### 7. Despliegue
- **Imagen Docker en GHCR** (`ghcr.io/tu-usuario/openclient`)
- **`docker run` con un comando** funciona
- **SQLite por defecto** (cero configuración), **Postgres opcional**
- **`.env.example`** documentado
- **Migraciones automáticas** al arrancar

> ✅ **Criterio de "MVP listo":** un usuario puede registrarse, importar 100 leads, definir su ICP, lanzar una campaña de 50 emails personalizados, ver respuestas y gestionar el pipeline — sin tocar la terminal.

---

## 🥈 Fase 2 — Diferenciación

### 8. Fuentes de leads automáticas (prospección)
- **Scrapers configurables** (webs públicas, directorios, Google Maps, LinkedIn público — con aviso legal)
- **Formularios web embebibles** (lead capture widget)
- **Integración con email entrante** (parsear consultas que llegan a tu bandeja)
- **APIs externas** (Apollo, Hunter, Clearbit — opcionales, con BYO key)
- **Enriquecimiento**: completar empresa, cargo, web, redes

### 9. Agente autónomo (el "wow")
- **Ciclo automático**: descubre → cualifica → redacta → envía → espera respuesta → seguimiento
- **Configurable por campaña** (ICP, tono, oferta, cadencia)
- **Aprobación humana opcional** (modo "borrador" vs "autónomo")
- **Memoria por lead** (recuerda interacciones previas)
- **Replanificación** si no hay respuestas (cambia ángulo, cadencia, canal)

### 10. Canales múltiples
- **Email** (ya en MVP)
- **LinkedIn** (DM manual asistido o automatizado — cuidado con ToS)
- **WhatsApp Business** (API oficial)
- **SMS** (Twilio)
- **Llamadas de voz con IA** (Fase 3, pero dejar la arquitectura lista)

### 11. Personalización avanzada
- **Tono configurable** (formal, cercano, directo, consultivo)
- **Idioma automático** (detecta idioma del lead y responde en el suyo)
- **A/B testing** de asuntos y mensajes
- **Secuencias ramificadas** (si responde → rama A; si no → rama B)

### 12. Analítica de ventas
- **Funnel de conversión** por campaña
- **Tasa de apertura, respuesta, reunión, cierre**
- **Mejores horarios/días** de envío
- **Rendimiento por ICP / segmento**
- **Coste por lead** (si usas APIs de pago)

### 13. Integraciones
- **Webhooks salientes** (nuevo lead, respuesta, deal ganado, etc.)
- **Zapier / n8n / Make**
- **Calendly / Cal.com** (agendar reuniones automáticamente)
- **Slack / Telegram** (notificaciones de leads calientes)
- **Google Sheets** (sync bidireccional)
- **HubSpot / Pipedrive** (exportar/importar — para no forzar migración)

---

## 🥉 Fase 3 — Escala y profesionalización

### 14. Multi-workspace y equipos
- **Workspaces** con datos aislados
- **Invitaciones y roles** (admin, comercial, solo lectura)
- **Asignación de leads** a comerciales
- **Round-robin** y reglas de reparto

### 15. Facturación y planes (si lo monetizas)
- **Stripe** integrado
- **Límites por plan** (leads, emails, campañas)
- **Trial / freemium**
- **Portal de cliente**

### 16. Compliance y seguridad
- **RGPD**: consentimiento, exportación, borrado ("derecho al olvido")
- **Lista de bajas (unsubscribe)** obligatoria y automática
- **Detección de spam** (evitar que tu dominio se queme)
- **Cifrado de secretos** en BD
- **Auditoría** (quién hizo qué)
- **SSO / OAuth** (Google, Microsoft)
- **2FA**

### 17. Escalabilidad técnica
- **Cola de trabajos** (BullMQ / Temporal) para envíos masivos
- **Rate limiting** por dominio/proveedor
- **Rotación de buzones** (múltiples cuentas SMTP)
- **Postgres** como BD principal en producción
- **Backups automáticos**

### 18. Extensibilidad
- **API REST pública** documentada (OpenAPI)
- **SDK** (JS/Python)
- **Plugins / sistema de extensiones**
- **Marketplace** de plantillas y cadencias
- **Modo "bring your own model"** con selección por tarea (ej. GPT-4 para cualificar, Llama local para redactar)

### 19. UX avanzada
- **App móvil** (o PWA)
- **Editor visual de cadencias** (drag & drop)
- **Constructor de ICP** asistido por IA
- **Chat con el agente** ("encuéntrame 20 leads de X y contáctalos")
- **Modo oscuro**

---

## 🧩 Features "killer" que diferencian de la competencia


1. **Agente autónomo con aprobación humana opcional** — la mayoría de CRMs con IA solo *asisten*; tú *actúas*.
2. **BYO-LLM + self-hosted** — privacidad real, coste controlado, sin lock-in. Muy vendible a agencias y empresas europeas.
3. **ICP → campaña en 5 minutos** — la fricción de configuración es lo que mata a los CRMs con IA. Si tu onboarding es "describe tu cliente ideal y dale a empezar", ganas.