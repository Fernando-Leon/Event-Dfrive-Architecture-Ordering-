#!/bin/bash

# Script de Inicio Rápido para el Sistema de Órdenes
# Author: Sistema de Órdenes EDA

echo "================================================"
echo "  Sistema de Órdenes - Event Driven Architecture"
echo "================================================"
echo ""

# Verificar Docker
echo "Verificando Docker..."
if ! docker ps &> /dev/null; then
    echo "❌ Docker no está corriendo. Por favor inicia Docker."
    exit 1
fi
echo "✓ Docker está corriendo"
echo ""

# Menú principal
echo "Selecciona una opción:"
echo "1. Iniciar todos los servicios (Docker Compose)"
echo "2. Detener todos los servicios"
echo "3. Ver logs de los servicios"
echo "4. Reiniciar servicios"
echo "5. Limpiar todo (servicios + volúmenes)"
echo "6. Ejecutar Test Producer (enviar mensajes de prueba)"
echo "7. Ver estado de los servicios"
echo "0. Salir"
echo ""

read -p "Opción: " option

case $option in
    1)
        echo ""
        echo "🚀 Iniciando todos los servicios..."
        docker-compose up -d --build
        echo ""
        echo "✓ Servicios iniciados!"
        echo ""
        echo "URLs importantes:"
        echo "  - Next.js Web: http://localhost:3000"
        echo "  - Ordering API: http://localhost:5000"
        echo "  - API Swagger: http://localhost:5000/swagger"
        echo "  - RabbitMQ Management: http://localhost:15672 (guest/guest)"
        echo ""
        echo "Para ver los logs: docker-compose logs -f"
        ;;
    2)
        echo ""
        echo "🛑 Deteniendo servicios..."
        docker-compose down
        echo "✓ Servicios detenidos!"
        ;;
    3)
        echo ""
        echo "Selecciona el servicio:"
        echo "1. Todos"
        echo "2. Consumer"
        echo "3. API"
        echo "4. Web"
        read -p "Opción: " logOption
        
        case $logOption in
            1) docker-compose logs -f ;;
            2) docker-compose logs -f ordering-consumer ;;
            3) docker-compose logs -f ordering-api ;;
            4) docker-compose logs -f ordering-web ;;
        esac
        ;;
    4)
        echo ""
        echo "🔄 Reiniciando servicios..."
        docker-compose restart
        echo "✓ Servicios reiniciados!"
        ;;
    5)
        echo ""
        echo "⚠️  Esto eliminará todos los contenedores y datos!"
        read -p "¿Estás seguro? (s/n): " confirm
        if [ "$confirm" = "s" ] || [ "$confirm" = "S" ]; then
            echo "🧹 Limpiando..."
            docker-compose down -v
            echo "✓ Todo limpio!"
        fi
        ;;
    6)
        echo ""
        echo "📨 Ejecutando Test Producer..."
        echo "Asegúrate de que RabbitMQ esté corriendo (docker-compose up -d rabbitmq)"
        echo ""
        cd Ordering.TestProducer
        dotnet run
        cd ..
        ;;
    7)
        echo ""
        echo "📊 Estado de los servicios:"
        docker-compose ps
        ;;
    0)
        echo ""
        echo "¡Hasta luego! 👋"
        ;;
    *)
        echo ""
        echo "❌ Opción no válida"
        ;;
esac

echo ""
