# Ordering Consumer

Servicio de consumidor de eventos para el sistema de órdenes. Este servicio escucha eventos de RabbitMQ/Kafka relacionados con órdenes.

## Arquitectura Event-Driven

Este consumer es parte de una arquitectura basada en eventos (EDA) donde:
- **API de Órdenes**: Publica eventos cuando se crean/actualizan/eliminan órdenes
- **Consumer**: Escucha estos eventos y los procesa
- **Cola de Mensajes**: RabbitMQ/Kafka actúa como intermediario

## Configuración

El archivo `appsettings.json` contiene la configuración de conexión a RabbitMQ:

```json
{
  "RabbitMQ": {
    "Host": "localhost",
    "Port": "5672",
    "Username": "guest",
    "Password": "guest",
    "VirtualHost": "/",
    "QueueName": "orders-queue",
    "ExchangeName": "orders-exchange",
    "RoutingKey": "order.*"
  }
}
```

## Ejecutar con Docker

```bash
docker build -t ordering-consumer .
docker run -e RabbitMQ__Host=rabbitmq ordering-consumer
```

## Ejecutar localmente

```bash
dotnet run
```

## Tipos de Eventos

- `OrderCreated`: Cuando se crea una nueva orden
- `OrderUpdated`: Cuando se actualiza una orden existente
- `OrderDeleted`: Cuando se elimina una orden

## Procesamiento de Eventos

El servicio procesa los eventos y puede:
- Guardar en base de datos
- Enviar notificaciones por email
- Actualizar inventario
- Llamar a otros microservicios
- Generar reportes
