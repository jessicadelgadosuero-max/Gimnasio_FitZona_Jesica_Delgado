# Gimnasio_FitZona_Jesica_Delgado

# Nombre: Jesica Delgado
# Matricula: 2024-3909

# Descripción del programa: 

Este programa es una aplicación de escritorio desarrollada en C# utilizando Windows Forms, destinada a gestionar las inscripciones mensuales de los clientes del gimnasio FitZona.

Permite registrar los datos personales del cliente, seleccionar un plan de membresía, agregar servicios adicionales y elegir la forma de pago. El sistema realiza automáticamente los cálculos correspondientes y muestra el subtotal, descuento, recargo y total que debe pagar el cliente.

La aplicación utiliza los controles Panel y GroupBox para organizar la información de manera clara y facilitar su utilización.

# Datos de entrada:

El programa recibe los siguientes datos:

1. Nombre completo del cliente.

2. Número de teléfono.

3. Edad del cliente

4. Plan de membresía:

Básico: RD$1,200.

Estándar: RD$1,800.

Premium: RD$2,500.

5. Servicios adicionales:

Entrenador personal: RD$1,000.

Casillero: RD$300.

Clases de spinning: RD$500.

6. Forma de pago:

Efectivo.

Tarjeta.

Transferencia.

# Datos que procesa: 

El programa valida que el nombre y el teléfono no estén vacíos, que se haya seleccionado un plan y que se haya elegido una forma de pago.

# También realiza los siguientes procesos:

1) Obtiene el precio del plan seleccionado.

2) Suma los precios de los servicios adicionales elegidos.

3) Calcula el subtotal de la inscripción.

4) Aplica un descuento del 5 % cuando el cliente selecciona efectivo.

5) Aplica un recargo del 3 % cuando el cliente selecciona tarjeta.

6) No aplica cambios cuando el cliente selecciona transferencia.

7) Calcula el total final que debe pagar el cliente.


# Datos de salida:

El programa presenta los siguientes resultados:

1. Subtotal de la inscripción.

2. Descuento aplicado.

3. Recargo aplicado.

4. Total a pagar.

  Los valores se muestran en pesos dominicanos, con dos decimales. Además, presenta mensajes de validación cuando faltan datos y permite limpiar el formulario o salir de la aplicación mediante confirmación. 


# Capturas del programa en ejecución:

1. Estado inicial del formulario:

<img width="1152" height="1012" alt="image" src="https://github.com/user-attachments/assets/aff574da-9658-4b2d-bf5f-c1078794628a" />


2. Cálculo realizado:

En esta captura se muestra un ejemplo de inscripción con el plan Estándar, los servicios de casillero y clases de spinning, y la forma de pago en efectivo.

El programa calcula un subtotal de RD$2,600.00, un descuento de RD$130.00 y un total a pagar de RD$2,470.00.

<img width="1145" height="1020" alt="image" src="https://github.com/user-attachments/assets/5711c483-32a8-41ac-bf01-db8aab988bb5" />



3. Mensaje de validación:

En esta captura se muestra un mensaje de advertencia cuando se intenta realizar un cálculo sin completar el nombre del cliente.


<img width="1157" height="1037" alt="image" src="https://github.com/user-attachments/assets/b7570e66-c59b-4320-8aff-fe737c4ea718" />



# Sistema que se utilizó:

Visual Studio Community.

Lenguaje de programación C#.

Windows Forms.NET.

   
