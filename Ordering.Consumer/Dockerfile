FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project file
COPY ["Ordering.Consumer/Ordering.Consumer.csproj", "Ordering.Consumer/"]

# Restore dependencies
RUN dotnet restore "Ordering.Consumer/Ordering.Consumer.csproj"

# Copy everything else
COPY Ordering.Consumer/ Ordering.Consumer/

# Build
WORKDIR "/src/Ordering.Consumer"
RUN dotnet build "Ordering.Consumer.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Ordering.Consumer.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Set environment variables
ENV RabbitMQ__Host=rabbitmq
ENV RabbitMQ__Port=5672
ENV RabbitMQ__Username=guest
ENV RabbitMQ__Password=guest

ENTRYPOINT ["dotnet", "Ordering.Consumer.dll"]
