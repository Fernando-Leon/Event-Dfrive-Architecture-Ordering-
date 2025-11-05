# Script de Inicio Rápido para el Sistema de Órdenes
# Author: Sistema de Órdenes EDA

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  Sistema de Órdenes - Event Driven Architecture" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Función para verificar si Docker está corriendo
function Test-DockerRunning {
    try {
        docker ps | Out-Null
        return $true
    }
    catch {
        return $false
    }
}

# Verificar Docker
Write-Host "Verificando Docker..." -ForegroundColor Yellow
if (-not (Test-DockerRunning)) {
    Write-Host "❌ Docker no está corriendo. Por favor inicia Docker Desktop." -ForegroundColor Red
    exit 1
}
Write-Host "✓ Docker está corriendo" -ForegroundColor Green
Write-Host ""

# Menú principal
Write-Host "Selecciona una opción:" -ForegroundColor Cyan
Write-Host "1. Iniciar todos los servicios (Docker Compose)" -ForegroundColor White
Write-Host "2. Detener todos los servicios" -ForegroundColor White
Write-Host "3. Ver logs de los servicios" -ForegroundColor White
Write-Host "4. Reiniciar servicios" -ForegroundColor White
Write-Host "5. Limpiar todo (servicios + volúmenes)" -ForegroundColor White
Write-Host "6. Ejecutar Test Producer (enviar mensajes de prueba)" -ForegroundColor White
Write-Host "7. Ver estado de los servicios" -ForegroundColor White
Write-Host "0. Salir" -ForegroundColor White
Write-Host ""

$option = Read-Host "Opción"

switch ($option) {
    "1" {
        Write-Host ""
        Write-Host "🚀 Iniciando todos los servicios..." -ForegroundColor Yellow
        docker-compose up -d --build
        Write-Host ""
        Write-Host "✓ Servicios iniciados!" -ForegroundColor Green
        Write-Host ""
        Write-Host "URLs importantes:" -ForegroundColor Cyan
        Write-Host "  - Next.js Web: http://localhost:3000" -ForegroundColor White
        Write-Host "  - Ordering API: http://localhost:5000" -ForegroundColor White
        Write-Host "  - API Swagger: http://localhost:5000/swagger" -ForegroundColor White
        Write-Host "  - RabbitMQ Management: http://localhost:15672 (guest/guest)" -ForegroundColor White
        Write-Host ""
        Write-Host "Para ver los logs: docker-compose logs -f" -ForegroundColor Gray
    }
    "2" {
        Write-Host ""
        Write-Host "🛑 Deteniendo servicios..." -ForegroundColor Yellow
        docker-compose down
        Write-Host "✓ Servicios detenidos!" -ForegroundColor Green
    }
    "3" {
        Write-Host ""
        Write-Host "Selecciona el servicio:" -ForegroundColor Cyan
        Write-Host "1. Todos" -ForegroundColor White
        Write-Host "2. Consumer" -ForegroundColor White
        Write-Host "3. API" -ForegroundColor White
        Write-Host "4. Web" -ForegroundColor White
        $logOption = Read-Host "Opción"
        
        switch ($logOption) {
            "1" { docker-compose logs -f }
            "2" { docker-compose logs -f ordering-consumer }
            "3" { docker-compose logs -f ordering-api }
            "4" { docker-compose logs -f ordering-web }
        }
    }
    "4" {
        Write-Host ""
        Write-Host "🔄 Reiniciando servicios..." -ForegroundColor Yellow
        docker-compose restart
        Write-Host "✓ Servicios reiniciados!" -ForegroundColor Green
    }
    "5" {
        Write-Host ""
        Write-Host "⚠️  Esto eliminará todos los contenedores y datos!" -ForegroundColor Red
        $confirm = Read-Host "¿Estás seguro? (s/n)"
        if ($confirm -eq "s" -or $confirm -eq "S") {
            Write-Host "🧹 Limpiando..." -ForegroundColor Yellow
            docker-compose down -v
            Write-Host "✓ Todo limpio!" -ForegroundColor Green
        }
    }
    "6" {
        Write-Host ""
        Write-Host "📨 Ejecutando Test Producer..." -ForegroundColor Yellow
        Write-Host "Asegúrate de que RabbitMQ esté corriendo (docker-compose up -d rabbitmq)" -ForegroundColor Gray
        Write-Host ""
        Set-Location -Path "Ordering.TestProducer"
        dotnet run
        Set-Location -Path ".."
    }
    "7" {
        Write-Host ""
        Write-Host "📊 Estado de los servicios:" -ForegroundColor Cyan
        docker-compose ps
    }
    "0" {
        Write-Host ""
        Write-Host "¡Hasta luego! 👋" -ForegroundColor Cyan
    }
    default {
        Write-Host ""
        Write-Host "❌ Opción no válida" -ForegroundColor Red
    }
}

Write-Host ""
