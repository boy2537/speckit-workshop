# Horizontal Scaling & High Availability Guide

This document outlines strategies for scaling the Task Board application to handle increased load and achieve high availability.

## Architecture Overview

The Task Board system consists of three main components:
1. **Blazor Server Frontend** - Handles client connections and real-time updates
2. **REST API** - Manages projects and tasks
3. **PostgreSQL Database** - Persists application state

## Horizontal Scaling Strategies

### 1. SignalR Backplane Configuration

By default, SignalR uses in-memory message routing which only works for a single server instance. To scale horizontally, implement a backplane.

#### Option A: Redis Backplane (Recommended for most cases)

Add Redis to your infrastructure and configure it in `Program.cs`:

```csharp
// In Program.cs, add to services:
builder.Services.AddSignalR()
    .AddStackExchangeRedis(options =>
    {
        options.ConnectionFactory = async writer =>
        {
            var connection = await ConnectionMultiplexer.ConnectAsync("redis-host:6379");
            return connection;
        };
    });
```

**Benefits:**
- Distributed message routing across multiple Blazor Server instances
- Automatic connection failover
- Sub-millisecond latency for most scenarios

**Deployment:**
- Use Azure Cache for Redis (Azure), ElastiCache (AWS), or self-hosted Redis
- Configure with replication for HA (Redis Sentinel or Redis Cluster)
- Use strong authentication; restrict to private networks only

#### Option B: Azure SignalR Service

For Azure deployments, use Azure SignalR Service for fully managed backplane:

```csharp
// In Program.cs:
builder.Services.AddSignalR()
    .AddAzureSignalR(options =>
    {
        options.ConnectionString = builder.Configuration.GetConnectionString("AzureSignalR");
    });
```

**Benefits:**
- Fully managed by Azure
- Automatic scaling based on connections
- Built-in monitoring and diagnostics

### 2. Load Balancing

Deploy multiple Blazor Server instances behind a load balancer:

```yaml
# Example: Docker Compose with nginx load balancer
services:
  nginx:
    image: nginx:latest
    ports:
      - "80:80"
    volumes:
      - ./nginx.conf:/etc/nginx/nginx.conf
    depends_on:
      - blazor1
      - blazor2
      - blazor3

  blazor1:
    build: .
    environment:
      - ASPNETCORE_URLS=http://+:80
      - DATABASE_URL=postgres://user:pass@postgres:5432/taskboard

  blazor2:
    build: .
    environment:
      - ASPNETCORE_URLS=http://+:80
      - DATABASE_URL=postgres://user:pass@postgres:5432/taskboard

  blazor3:
    build: .
    environment:
      - ASPNETCORE_URLS=http://+:80
      - DATABASE_URL=postgres://user:pass@postgres:5432/taskboard
```

**Load Balancer Configuration:**

```nginx
upstream blazor_backend {
    server blazor1:80;
    server blazor2:80;
    server blazor3:80;
}

server {
    listen 80;
    location / {
        proxy_pass http://blazor_backend;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "upgrade";
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### 3. Database High Availability

#### Option A: PostgreSQL Replication (Master-Slave)

```bash
# Primary server configuration (postgresql.conf)
wal_level = replica
max_wal_senders = 10
wal_keep_size = 1GB

# Create replication user
CREATE USER replication WITH REPLICATION ENCRYPTED PASSWORD 'your_password';
```

Update connection string to use a read replica for read-only queries:

```csharp
// In Program.cs or appsettings.json:
var primaryConnection = builder.Configuration.GetConnectionString("DefaultConnection");
var replicaConnection = builder.Configuration.GetConnectionString("ReplicaConnection");

// Use replica for read-heavy queries
builder.Services.AddDbContext<TaskBoardDbContext>(options =>
{
    // Writes go to primary
    options.UseNpgsql(primaryConnection);
});
```

#### Option B: PostgreSQL Clustering (Patroni + etcd)

For automatic failover without manual intervention:

```yaml
# docker-compose example with Patroni
postgres1:
  image: patroni:latest
  environment:
    PATRONI_NAME: postgres1
    PATRONI_ETCD_HOSTS: etcd:2379
    PATRONI_POSTGRESQL_DATA_DIR: /var/lib/postgresql/data
    PATRONI_POSTGRESQL_PGPASS: /var/lib/postgresql/.pgpass
  depends_on:
    - etcd

postgres2:
  image: patroni:latest
  environment:
    PATRONI_NAME: postgres2
    PATRONI_ETCD_HOSTS: etcd:2379
  depends_on:
    - etcd

etcd:
  image: quay.io/coreos/etcd:latest
  ports:
    - "2379:2379"
```

Connection string automatically redirects to the current leader.

#### Option C: Managed Database Services

**AWS RDS:**
- Use Multi-AZ deployments for automatic failover
- Enable read replicas for scaling read capacity
- Automated backups and point-in-time recovery

**Azure Database for PostgreSQL:**
- Single server or flexible server with HA
- Automatic failover with configurable RPO
- Geo-redundant backups

**Google Cloud SQL:**
- High availability configuration with automatic failover
- Read replicas for scaling
- Automated backups across regions

### 4. Caching Strategy

Add a distributed cache layer to reduce database load:

```csharp
// In Program.cs
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

// In services, add caching:
public class ProjectService
{
    private readonly IDistributedCache _cache;

    public async Task<IEnumerable<Project>> ListAsync(...)
    {
        var cacheKey = $"projects_list_{pageNumber}_{pageSize}";
        var cachedData = await _cache.GetStringAsync(cacheKey);
        if (!string.IsNullOrEmpty(cachedData))
        {
            return JsonSerializer.Deserialize<IEnumerable<Project>>(cachedData);
        }

        var projects = await _context.Projects
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await _cache.SetStringAsync(cacheKey, 
            JsonSerializer.Serialize(projects),
            new DistributedCacheEntryOptions 
            { 
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) 
            });

        return projects;
    }
}
```

## Monitoring & Observability at Scale

### Application Metrics

Enable Prometheus metrics for monitoring:

```csharp
// Program.cs already includes:
app.MapMetrics();
```

**Key metrics to monitor:**
- Request latency (p50, p95, p99)
- Error rate and error types
- Active user connections (SignalR)
- Task creation/update/delete rates
- Database connection pool usage

### Distributed Tracing

Enhance OpenTelemetry configuration for correlation across services:

```csharp
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("TaskBoard"))
    .WithTracing(tb => tb
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddJaegerExporter(options =>
        {
            options.AgentHost = "jaeger-agent";
            options.AgentPort = 6831;
        }))
    .WithMetrics(mb => mb
        .AddAspNetCoreInstrumentation()
        .AddPrometheusExporter());
```

### Logging at Scale

Configure log aggregation (ELK Stack, Datadog, etc.):

```csharp
builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Service", "TaskBoard")
        .WriteTo.Console()
        .WriteTo.Seq("http://seq-server:5341")  // Log aggregation
);
```

## Deployment Patterns

### Kubernetes Deployment

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: taskboard-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: taskboard-api
  template:
    metadata:
      labels:
        app: taskboard-api
    spec:
      containers:
      - name: taskboard
        image: taskboard:latest
        ports:
        - containerPort: 80
        env:
        - name: DATABASE_URL
          valueFrom:
            secretKeyRef:
              name: db-credentials
              key: connection-string
        - name: ASPNETCORE_URLS
          value: http://+:80
        resources:
          requests:
            memory: "256Mi"
            cpu: "250m"
          limits:
            memory: "512Mi"
            cpu: "500m"
        livenessProbe:
          httpGet:
            path: /health
            port: 80
          initialDelaySeconds: 10
          periodSeconds: 10
        readinessProbe:
          httpGet:
            path: /ready
            port: 80
          initialDelaySeconds: 5
          periodSeconds: 5
---
apiVersion: v1
kind: Service
metadata:
  name: taskboard-service
spec:
  selector:
    app: taskboard-api
  ports:
  - protocol: TCP
    port: 80
    targetPort: 80
  type: LoadBalancer
```

### Docker Swarm Deployment

```bash
docker service create \
  --name taskboard-api \
  --replicas 3 \
  --publish 80:80 \
  -e DATABASE_URL="postgres://user:pass@postgres:5432/taskboard" \
  -e ASPNETCORE_URLS="http://+:80" \
  taskboard:latest
```

## Performance Optimization Checklist

- [ ] Configure SignalR backplane (Redis or Azure SignalR)
- [ ] Implement load balancing across multiple instances
- [ ] Set up database replication or managed HA service
- [ ] Add distributed caching layer
- [ ] Enable query result caching where appropriate
- [ ] Implement connection pooling in database driver
- [ ] Monitor metrics and set up alerting
- [ ] Configure log aggregation
- [ ] Test failover scenarios
- [ ] Document runbook for incident response

## Recommended Scaling Timeline

**Phase 1: Single Instance** (0-1K users)
- Single Blazor Server instance
- Single PostgreSQL instance
- Basic monitoring

**Phase 2: Load Balanced** (1K-10K users)
- 2-3 Blazor Server instances behind load balancer
- PostgreSQL with read replicas
- Redis for caching and SignalR backplane

**Phase 3: Regional Distribution** (10K-100K users)
- Regional deployments with CDN
- Database clustering or managed HA
- Advanced monitoring and alerting
- Kubernetes or Docker Swarm orchestration

**Phase 4: Global Scale** (100K+ users)
- Multi-region deployment
- Geo-replicated databases
- Event-driven architecture for async processing
- Dedicated infrastructure team

## Testing at Scale

Use load testing tools to validate scaling assumptions:

```bash
# Using k6 for load testing
k6 run --vus 100 --duration 30s loadtest.js
```

Monitor key metrics during load tests to identify bottlenecks.

## References

- [SignalR Backplane Documentation](https://docs.microsoft.com/en-us/aspnet/core/signalr/scale)
- [PostgreSQL High Availability](https://www.postgresql.org/docs/current/warm-standby.html)
- [Kubernetes Best Practices](https://kubernetes.io/docs/concepts/configuration/overview/)
- [OpenTelemetry ASP.NET Core](https://github.com/open-telemetry/opentelemetry-dotnet)
