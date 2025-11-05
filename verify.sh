#!/bin/bash

# Script de Verificación del Sistema
# Verifica que todos los componentes estén funcionando correctamente

echo "================================================"
echo "  Verificación del Sistema de Órdenes"
echo "================================================"
echo ""

allOk=true

# Verificar Docker
echo "Verificando Docker..."
if docker ps &> /dev/null; then
    echo "✓ Docker está corriendo"
else
    echo "✗ Docker NO está corriendo"
    allOk=false
fi
echo ""

# Verificar servicios Docker
echo "Verificando servicios Docker..."
services=$(docker-compose ps --services 2>/dev/null)
if [ ! -z "$services" ]; then
    for service in $services; do
        status=$(docker-compose ps $service --format "{{.Status}}" 2>/dev/null)
        if [[ $status == *"Up"* ]]; then
            echo "✓ $service está corriendo"
        else
            echo "✗ $service NO está corriendo"
            allOk=false
        fi
    done
else
    echo "✗ No se encontraron servicios"
    allOk=false
fi
echo ""

# Esperar un momento para que los servicios estén listos
echo "Esperando a que los servicios estén listos..."
sleep 3
echo ""

# Verificar URLs
echo "Verificando URLs..."

# Frontend
if curl -s -o /dev/null -w "%{http_code}" http://localhost:3000 | grep -q "200"; then
    echo "✓ Frontend (Next.js) está accesible"
else
    echo "✗ Frontend (Next.js) NO está accesible"
    allOk=false
fi

# RabbitMQ
if curl -s -o /dev/null -w "%{http_code}" http://localhost:15672 | grep -q "200"; then
    echo "✓ RabbitMQ Management está accesible"
else
    echo "✗ RabbitMQ Management NO está accesible"
    allOk=false
fi

# API Swagger
if curl -s -o /dev/null -w "%{http_code}" http://localhost:5000/swagger/index.html | grep -q "200"; then
    echo "✓ API Swagger está accesible"
else
    echo "✗ API Swagger NO está accesible"
    allOk=false
fi
echo ""

# Verificar Consumer
echo "Verificando Consumer..."
if docker-compose logs --tail 50 ordering-consumer 2>/dev/null | grep -q "Consumer started"; then
    echo "✓ Consumer está iniciado"
else
    echo "✗ Consumer NO parece estar iniciado correctamente"
    echo "  Ver logs: docker-compose logs ordering-consumer"
    allOk=false
fi
echo ""

# Verificar conexión a RabbitMQ desde Consumer
if docker-compose logs --tail 50 ordering-consumer 2>/dev/null | grep -q "Connected to RabbitMQ"; then
    echo "✓ Consumer conectado a RabbitMQ"
else
    echo "⚠ Consumer puede no estar conectado a RabbitMQ"
    echo "  Ver logs: docker-compose logs ordering-consumer"
fi
echo ""

# Resumen
echo "================================================"
if [ "$allOk" = true ]; then
    echo "  ✓ SISTEMA FUNCIONANDO CORRECTAMENTE"
    echo "================================================"
    echo ""
    echo "URLs disponibles:"
    echo "  - Frontend:       http://localhost:3000"
    echo "  - API Swagger:    http://localhost:5000/swagger"
    echo "  - RabbitMQ:       http://localhost:15672"
    echo "    (Usuario: guest, Password: guest)"
else
    echo "  ⚠ ALGUNOS COMPONENTES NO FUNCIONAN"
    echo "================================================"
    echo ""
    echo "Acciones sugeridas:"
    echo "  1. Ver logs: docker-compose logs -f"
    echo "  2. Reiniciar: docker-compose restart"
    echo "  3. Reconstruir: docker-compose down -v && docker-compose up -d --build"
    echo ""
    echo "Ver TESTING.md para más ayuda"
fi
echo ""
