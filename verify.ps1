# Script de Verificación del Sistema
# Verifica que todos los componentes estén funcionando correctamente

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  Verificación del Sistema de Órdenes" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

$allOk = $true

# Función para verificar URL
function Test-Url {
    param($url, $name)
    try {
        $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
        if ($response.StatusCode -eq 200) {
            Write-Host "✓ $name está accesible" -ForegroundColor Green
            return $true
        }
    }
    catch {
        Write-Host "✗ $name NO está accesible" -ForegroundColor Red
        return $false
    }
}

# Verificar Docker
Write-Host "Verificando Docker..." -ForegroundColor Yellow
try {
    docker ps | Out-Null
    Write-Host "✓ Docker está corriendo" -ForegroundColor Green
}
catch {
    Write-Host "✗ Docker NO está corriendo" -ForegroundColor Red
    $allOk = $false
}
Write-Host ""

# Verificar servicios Docker
Write-Host "Verificando servicios Docker..." -ForegroundColor Yellow
$services = docker-compose ps --services 2>$null
if ($services) {
    foreach ($service in $services) {
        $status = docker-compose ps $service --format "{{.Status}}" 2>$null
        if ($status -match "Up") {
            Write-Host "✓ $service está corriendo" -ForegroundColor Green
        }
        else {
            Write-Host "✗ $service NO está corriendo" -ForegroundColor Red
            $allOk = $false
        }
    }
}
else {
    Write-Host "✗ No se encontraron servicios" -ForegroundColor Red
    $allOk = $false
}
Write-Host ""

# Esperar un momento para que los servicios estén listos
Write-Host "Esperando a que los servicios estén listos..." -ForegroundColor Yellow
Start-Sleep -Seconds 3
Write-Host ""

# Verificar URLs
Write-Host "Verificando URLs..." -ForegroundColor Yellow
$frontendOk = Test-Url "http://localhost:3000" "Frontend (Next.js)"
$rabbitMqOk = Test-Url "http://localhost:15672" "RabbitMQ Management"
$apiOk = Test-Url "http://localhost:5000/swagger/index.html" "API Swagger"

if (-not $frontendOk) { $allOk = $false }
if (-not $rabbitMqOk) { $allOk = $false }
if (-not $apiOk) { $allOk = $false }
Write-Host ""

# Verificar Consumer
Write-Host "Verificando Consumer..." -ForegroundColor Yellow
$consumerLogs = docker-compose logs --tail 50 ordering-consumer 2>$null | Select-String "Consumer started"
if ($consumerLogs) {
    Write-Host "✓ Consumer está iniciado" -ForegroundColor Green
}
else {
    Write-Host "✗ Consumer NO parece estar iniciado correctamente" -ForegroundColor Red
    Write-Host "  Ver logs: docker-compose logs ordering-consumer" -ForegroundColor Gray
    $allOk = $false
}
Write-Host ""

# Verificar conexión a RabbitMQ desde Consumer
$rabbitConnection = docker-compose logs --tail 50 ordering-consumer 2>$null | Select-String "Connected to RabbitMQ"
if ($rabbitConnection) {
    Write-Host "✓ Consumer conectado a RabbitMQ" -ForegroundColor Green
}
else {
    Write-Host "⚠ Consumer puede no estar conectado a RabbitMQ" -ForegroundColor Yellow
    Write-Host "  Ver logs: docker-compose logs ordering-consumer" -ForegroundColor Gray
}
Write-Host ""

# Resumen
Write-Host "================================================" -ForegroundColor Cyan
if ($allOk) {
    Write-Host "  ✓ SISTEMA FUNCIONANDO CORRECTAMENTE" -ForegroundColor Green
    Write-Host "================================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "URLs disponibles:" -ForegroundColor Cyan
    Write-Host "  - Frontend:       http://localhost:3000" -ForegroundColor White
    Write-Host "  - API Swagger:    http://localhost:5000/swagger" -ForegroundColor White
    Write-Host "  - RabbitMQ:       http://localhost:15672" -ForegroundColor White
    Write-Host "    (Usuario: guest, Password: guest)" -ForegroundColor Gray
}
else {
    Write-Host "  ⚠ ALGUNOS COMPONENTES NO FUNCIONAN" -ForegroundColor Yellow
    Write-Host "================================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Acciones sugeridas:" -ForegroundColor Yellow
    Write-Host "  1. Ver logs: docker-compose logs -f" -ForegroundColor White
    Write-Host "  2. Reiniciar: docker-compose restart" -ForegroundColor White
    Write-Host "  3. Reconstruir: docker-compose down -v && docker-compose up -d --build" -ForegroundColor White
    Write-Host ""
    Write-Host "Ver TESTING.md para más ayuda" -ForegroundColor Gray
}
Write-Host ""
