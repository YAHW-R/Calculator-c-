# Calculadora C# WPF

Este proyecto es una aplicación de calculadora robusta y altamente configurable construida con C# y WPF (.NET 8.0). No solo realiza operaciones aritméticas básicas, sino que también incluye sistemas personalizados de gestión de configuración, historial y soporte multi-idioma.

## 🚀 Características Principales

- **Cálculo Dinámico**: Utiliza `DataTable.Compute` para evaluar expresiones matemáticas complejas directamente desde el input de texto.
- **Sistema de Historial (CSV)**: Implementación propia para guardar y recuperar el historial de operaciones en archivos CSV.
- **Configuración Persistente (JSON)**: Los ajustes del usuario (rutas, teclas de acceso rápido, idioma) se guardan automáticamente en un archivo `Config.json`.
- **Soporte Multi-idioma (XML)**: Sistema de localización dinámico que carga traducciones (Español/Inglés) desde archivos XML externos.
- **Funcionalidad ANS**: Permite reutilizar el último resultado obtenido en la siguiente operación.
- **Atajos de Teclado Personalizables**: Configuración de teclas rápidas para cargar el historial o usar el resultado anterior (ANS).
- **Interfaz Moderna**: Estilos personalizados definidos en XAML para una apariencia limpia y botones generados dinámicamente en tiempo de ejecución.

## 📁 Estructura del Proyecto

- `calculator.xaml / .cs`: Ventana principal y lógica de control de la calculadora.
- `Settings.xaml / .cs`: Interfaz para ajustar preferencias del sistema.
- `Model/`: 
    - `CSV.cs`: Lógica personalizada para el manejo de archivos de datos.
    - `JsonConfig.cs`: Gestión de la configuración mediante serialización JSON.
    - `XML.cs`: Sistema de carga y guardado de idiomas mediante XML.
    - `Lenguage.cs`: Modelos de datos para la localización.
- `Lenguaje/`: Directorio con archivos `Spanish.lt.xml` y `English.lt.xml`.
- `Style.xaml`: Diccionario de recursos para el diseño visual.

## 🛠️ Tecnologías Utilizadas

- **Lenguaje**: C# 12
- **Framework**: .NET 8.0 Windows (WPF)
- **Formatos de Datos**: JSON (Config), XML (Idiomas), CSV (Historial)

## ⚙️ Instalación y Ejecución

### Requisitos Previos
- Tener instalado el **SDK de .NET 8.0**.
- (Opcional) Visual Studio 2022 o VS Code con la extensión de C#.

### Pasos para ejecutar
1. Clona o descarga este repositorio.
2. Abre una terminal en la carpeta raíz del proyecto.
3. Restaura las dependencias:
   ```bash
   dotnet restore
   ```
4. Ejecuta la aplicación:
   ```bash
   dotnet run
   ```

## ⌨️ Atajos por Defecto
- **Enter**: Calcular resultado.
- **Tecla A**: Cargar último resultado (ANS).
- **Tecla C**: Cargar historial / Limpiar pantalla.

---
Desarrollado como un proyecto integral de C# demostrando el uso de WPF, manejo de archivos y patrones de diseño.
