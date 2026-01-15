# Patrón Observer en C#

Este repositorio contiene una implementación sencilla del **patrón de diseño Observer** utilizando **C#** y una aplicación de consola.

El ejemplo simula una **estación climática** que notifica automáticamente a distintas pantallas cuando cambia la temperatura.

---

## 🧠 ¿Qué es el patrón Observer?

El patrón Observer define una relación **uno a muchos**, donde múltiples objetos (observadores) se suscriben a un objeto principal (sujeto) y son notificados automáticamente cuando su estado cambia.

Se utiliza cuando:
- Varios objetos dependen del estado de otro
- Se busca bajo acoplamiento
- Se necesita notificación automática de cambios

---

## 🌡️ Ejemplo del proyecto

- **EstacionClimatica**  
  Actúa como el sujeto observado. Gestiona la temperatura y notifica a los observadores.

- **IObservador**  
  Interfaz que define el método `Actualizar()` para recibir cambios.

- **PantallaCelular**  
  Observador que muestra la temperatura recibida.

- **PantallaWeb**  
  Observador que reacciona de forma diferente si la temperatura es alta.

---

## 🧩 Estructura del código

- `IObservador`: Interfaz de los observadores
- `IClima`: Interfaz del sujeto
- `EstacionClimatica`: Sujeto concreto
- `PantallaCelular` y `PantallaWeb`: Observadores concretos
- `Program`: Ejemplo de uso del patrón

---

## ▶️ Flujo de ejecución

1. Se crean los observadores
2. Se suscriben a la estación climática
3. La temperatura cambia
4. Todos los observadores reciben la notificación automáticamente
5. Cada observador reacciona según su propia lógica

---

## ✅ Beneficios del patrón Observer

- Bajo acoplamiento entre sujeto y observadores
- Facilita la extensión del sistema
- Cumple con el principio **Open/Closed**
- Ideal para sistemas de eventos y notificaciones

---

## 🛠️ Tecnologías utilizadas

- Lenguaje: **C#**
- Tipo de proyecto: **Aplicación de consola**
- Paradigma: **Programación Orientada a Objetos**

---

## 📚 Uso educativo

Este proyecto fue creado con fines **educativos**, como ejemplo práctico del patrón Observer para estudiantes y desarrolladores que están aprendiendo patrones de diseño.

