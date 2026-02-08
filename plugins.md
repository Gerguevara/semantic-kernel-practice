# Semantic Kernel Plugins - Guía de Estructura

Esta guía explica cómo crear y estructurar plugins para Semantic Kernel (SK) en este proyecto.

## Estructura de Carpetas

```
Plugins/
└── NombreDelPlugin/           # Nombre del plugin
    └── NombreDeFuncion/       # Nombre de la función (será el nombre que usarás en código)
        ├── skprompt.txt       # Plantilla del prompt (nombre exacto requerido)
        └── config.json        # Configuración del plugin
```

### Ejemplo en Este Proyecto

```
Plugins/
└── CarrearCoach/
    └── Prompts/
        ├── skprompt.txt
        └── config.json
```

---

## Archivos Requeridos

### 1. `skprompt.txt`

Contiene la plantilla del prompt. **El nombre del archivo debe ser exactamente `skprompt.txt`**.

```xml
<message role="system">
    Tu descripción del asistente aquí.
</message>

<message role="user">{{$nombreVariable}}</message>

<message role="assistant">Respuesta esperada...</message>
```

### 2. `config.json`

Configuración del plugin con parámetros de ejecución y variables de entrada.

```json
{
    "$schema": 1,
    "type": "completion",
    "description": "Descripción de lo que hace el plugin",
    "execution_settings": {
        "default": {
            "max_tokens": 500,
            "temperature": 0
        }
    },
    "input_variables": [
        {
            "name": "nombreVariable",
            "description": "Descripción de la variable",
            "required": true
        }
    ]
}
```

---

## ⚠️ Sintaxis de Variables - MUY IMPORTANTE

En Semantic Kernel, la sintaxis para variables y funciones es diferente:

| Sintaxis | Significado | Ejemplo |
|----------|-------------|---------|
| `{{$variable}}` | **Variable** - Sustituye un valor pasado como argumento | `{{$careerFocus}}` |
| `{{funcion}}` | **Función** - Llama a otra función del kernel | `{{GetTime}}` |

### ❌ Error Común

```text
{{careerFocus}}   ← INCORRECTO: SK buscará una FUNCIÓN llamada "careerFocus"
```

### ✅ Correcto

```text
{{$careerFocus}}  ← CORRECTO: SK sustituirá la VARIABLE "careerFocus"
```

---

## Uso en Código C#

### Cargar el Plugin

```csharp
// Cargar desde el directorio del plugin específico
var plugin = kernel.CreatePluginFromPromptDirectory("Plugins/CarrearCoach");
```

### Invocar una Función

```csharp
// Crear argumentos con los nombres definidos en config.json
var arguments = new KernelArguments { ["careerFocus"] = valorDelUsuario };

// Invocar la función (el nombre es el nombre de la carpeta, ej: "Prompts")
var result = await kernel.InvokeAsync(plugin["Prompts"], arguments);
```

---

## Configuración del Proyecto (.csproj)

Para que los archivos del plugin se copien al directorio de salida:

```xml
<ItemGroup>
  <None Update="Plugins\**\*">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

---

## Checklist para Crear un Nuevo Plugin

- [ ] Crear carpeta: `Plugins/MiPlugin/MiFuncion/`
- [ ] Crear `skprompt.txt` con la plantilla del prompt
- [ ] Usar `{{$variable}}` para variables (con `$`)
- [ ] Crear `config.json` con la configuración
- [ ] Definir `input_variables` en config.json
- [ ] Verificar que `.csproj` copie los archivos al output
- [ ] Ejecutar `dotnet clean` antes de probar cambios
