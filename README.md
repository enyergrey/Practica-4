# Área 4 – Ejercicios usando Windows Forms

## Descripción general
Este proyecto contiene la solución a los cuatro ejercicios propuestos en la
tarea del Área 4, desarrollados en **C# con Windows Forms (.NET)**. Cada
ejercicio es un formulario independiente que cumple con los requisitos
especificados en la guía de la tarea.

## Integrantes del grupo
- Nombre 1
- Nombre 2
- Nombre 3
- Nombre 4

## Tecnologías utilizadas
- C# (.NET Framework / .NET 6+)
- Windows Forms
- Visual Studio 2022 (o superior)

## Estructura del proyecto
```
├── Ejercicio1_ConversorUnidades/
│   └── Form1.cs
├── Ejercicio2_ControlAsistencia/
│   └── Form1.cs
├── Ejercicio3_MenuColmado/
│   └── Form1.cs
├── Ejercicio4_RegistroClientes/
│   └── Form1.cs
└── README.md
```

---

## 1. Conversor de unidades (Básico)
**Objetivo:** convertir valores entre km/millas y °C/°F.

**Controles utilizados:**
- `ComboBox` — selecciona el tipo de conversión.
- `TextBox` — ingresa el valor a convertir.
- `Button` — ejecuta la conversión.
- `Label` — muestra el resultado.

**Funcionalidad:**
1. El usuario elige el tipo de conversión en el ComboBox.
2. Escribe el valor numérico en el TextBox.
3. Presiona el botón "Convertir".
4. El resultado se muestra en el Label, con validación si el valor no es numérico.

📸 **Captura de pantalla:**
`[Inserte aquí la captura del formulario en ejecución]`

---

## 2. Control de asistencia (Intermedio)
**Objetivo:** registrar la asistencia de un grupo de estudiantes.

**Controles utilizados:**
- `ListBox` — lista de estudiantes.
- `CheckBox` — marca "presente" para el estudiante seleccionado.
- `Button` — genera el resumen de asistencia.

**Funcionalidad:**
1. El usuario selecciona un estudiante en el ListBox.
2. Marca o desmarca el CheckBox "Presente" según corresponda.
3. Al presionar "Generar Resumen", se muestra un mensaje con el listado
   completo de presentes/ausentes y los totales.

📸 **Captura de pantalla:**
`[Inserte aquí la captura del formulario en ejecución]`

---

## 3. Menú del colmado (Intermedio)
**Objetivo:** calcular el total de una compra según producto, cantidad y forma de pago.

**Controles utilizados:**
- `ComboBox` — productos disponibles con su precio.
- `TextBox` — cantidad a comprar.
- `RadioButton` — forma de pago (efectivo o tarjeta, con recargo del 5%).
- `Button` — calcula el total.
- `Label` — muestra el total final.

**Funcionalidad:**
1. El usuario selecciona un producto y escribe la cantidad.
2. Elige la forma de pago.
3. Presiona "Calcular Total" y el Label muestra el monto final
   (con recargo si aplica pago con tarjeta).

📸 **Captura de pantalla:**
`[Inserte aquí la captura del formulario en ejecución]`

---

## 4. Registro de clientes (Avanzado)
**Objetivo:** registrar clientes validando los datos ingresados.

**Controles utilizados:**
- `TextBox` (x3) — nombre, teléfono y correo.
- `Button` — registra al cliente.
- `ListBox` — acumula los clientes registrados.

**Funcionalidad:**
1. El usuario llena los campos de nombre, teléfono y correo.
2. El sistema valida:
   - Que el nombre no esté vacío.
   - Que el teléfono tenga el formato `809-555-1234`.
   - Que el correo tenga un formato válido (`usuario@dominio.com`).
3. Si todo es válido, el cliente se agrega al ListBox y los campos se limpian.

📸 **Captura de pantalla:**
`[Inserte aquí la captura del formulario en ejecución]`

---

## Cómo ejecutar cada ejercicio
1. Abrir Visual Studio y crear un nuevo proyecto **"Windows Forms App"** (C#).
2. Reemplazar el contenido del archivo `Form1.cs` generado por defecto con
   el código del ejercicio correspondiente (carpeta `EjercicioX_.../Form1.cs`).
3. Presionar **F5** o el botón "Iniciar" para ejecutar el formulario.
4. Probar la funcionalidad y tomar la captura de pantalla del formulario
   en ejecución para pegarla en este README (reemplazando el texto
   `[Inserte aquí la captura...]`).

## Notas
- Se desarrollaron los **cuatro ejercicios** propuestos (el mínimo requerido era dos).
- Cada formulario es independiente y puede ejecutarse por separado.
