# Hospital Management System - .NET 8 Microservices

This solution contains four ASP.NET Core Web API microservices:
- PatientService
- DoctorService
- AppointmentService
- BillingService

Each service uses:
- .NET 8
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI

## Solution structure
- `PatientService/`
- `DoctorService/`
- `AppointmentService/`
- `BillingService/`
- `docker-compose.yml`
- `k8s/`

## Local run (without Docker)
Run each service from its own folder:

```powershell
dotnet restore
dotnet run
```

## Docker compose

```powershell
docker compose up --build
```

Service URLs:
- PatientService: `http://localhost:5001/swagger`
- DoctorService: `http://localhost:5002/swagger`
- AppointmentService: `http://localhost:5003/swagger`
- BillingService: `http://localhost:5004/swagger`

## Kubernetes
Update image names in `k8s/*.yaml` from `your-dockerhub-username/...` to your registry.

Apply manifests:

```powershell
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/sqlserver.yaml
kubectl apply -f k8s/patientservice.yaml
kubectl apply -f k8s/doctorservice.yaml
kubectl apply -f k8s/appointmentservice.yaml
kubectl apply -f k8s/billingservice.yaml
```
