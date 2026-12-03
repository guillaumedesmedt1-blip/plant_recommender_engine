# Plant recommender engine

The plant recommender engine returns recommended plants based on user input.

## Overview
The plant recommender makes personalised recommendations on what plant a user should chose. It bases that off
the available light, watering frequency, difficulty level and category that are indicated by the user. To find
the right plant it looks for a plant in the plant.csv dataset to find plants that matches those requirements
and returns them. I built this project for an assignment of the Cloud & DevOps course. I chose for a plant 
recommender because of my plant hobby (I collect tropical plants).

### Current Recommendation Logic
The current baseline recommender filters plants based on the requested difficulty level.

## Features        
- ASP.NET Core Web API
- Plant data loaded from CSV
- Recommendation endpoint based on difficulty
- Dockerized application
- Docker Compose support
- GitHub Actions build pipeline

## Demo: Live API

The Plant Recommender Engine is deployed on Google Cloud Run and is publicly accessible.

**Base URL:** https://plant-recommender-620884729210.europe-west1.run.app/

### Available endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/` | API welcome message |
| GET | `/api/recommendations/easy` | Easy-care plants |
| GET | `/api/recommendations/medium` | Medium-difficulty plants |
| GET | `/api/recommendations/hard` | High-difficulty plants |

The recommendation endpoints return plant recommendations in JSON format.

## Project Structure 
- app
    - controllers
    - Models
    - Services
- Data
    - plant.csv
- .dockerignore
- .env.example
- appsettings.Development.json
- appsettings.json
- compose.yaml
- Dockerfile
- plant_recommender_engine.csproj
- plant_recommender_engine.http
- Program.cs
- README.md

## requirements
Before starting the project, make sure the following software is installed:
- Docker
- Git

## Tech Stack
Languages: C#
Frameworks: ASP.NET Core-framework
Database: plant.csv
Tools: 

## Getting Started  
Clone the repository:
```
git clone https://github.com/guillaumedesmedt1-blip/plant_recommender_engine.git
cd plant_recommender_engine
```
Start the application with command:
```
docker compose up --build
```

The API will be available at:
```
http://localhost:8080

```
Stop the running containers with:
```
docker compose down
```
### Local API usage
When running the application locally using Docker Compose,
the API is available at:

http://localhost:8080

With endpoint:
/api/recommendations/{difficulty}

Example request:
http://localhost:8080/api/recommendations/easy

Available difficulties: easy, medium, hard

### Stopping the application:
Stop the running containers with:
```
docker compose down
```

### Environment variables
The project uses .env.example to document required environment variables. Create your own .env file when needed:
```
copy .env.example .env
```
The .env file is excluded from Git and should never contain secrets that are committed to the repository. Currently, the application does not require any secrets.

### Docker
The application is built using a multi-stage Docker build:
1. The .NET SDK image builds and publishes the application.
2. The ASP.NET Core runtime image runs the published application.
Docker Compose builds and starts the application with:
```
docker compose up --build
```

### CI/CD Pipeline

The project uses GitHub Actions for Continuous Integration and Continuous Deployment (CI/CD).

The pipeline automatically performs the following steps:

1. Check out the source code.
2. Set up the .NET environment.
3. Restore project dependencies.
4. Build the application.
5. Execute the test command.
6. Build the Docker image.
7. Authenticate to Google Cloud.
8. Tag the Docker image using the Git commit SHA.
9. Push the Docker image to Google Artifact Registry.
10. Deploy the new version to Google Cloud Run.

Pull requests targeting the `main` branch trigger the build and validation steps. Pushes to the `main` branch trigger both the build and deployment steps.

No manual deployment is required after pushing changes to the `main` branch.

## Deployment Architecture

The application is deployed using a container-based cloud architecture on Google Cloud Platform (GCP).

The deployment architecture consists of:

- **GitHub:** source code and version control.
- **GitHub Actions:** automated build and deployment pipeline.
- **Docker:** application containerization.
- **Google Artifact Registry:** storage of Docker images.
- **Google Cloud Run:** serverless execution of the containerized application.

The application is deployed in the `europe-west1` region (Belgium).

Each successful deployment creates a new Cloud Run revision while maintaining the same public service URL. Previous revisions allow the application to be rolled back if necessary.

```mermaid
flowchart TD
    A[Developer - VS Code] -->|Git push| B[GitHub]
    B --> C[GitHub Actions]
    C --> D[Build and validate application]
    D --> E[Build Docker image]
    E --> F[Authenticate via WIF]
    F --> G[Google Artifact Registry]
    G --> H[Google Cloud Run]
    H --> I[Public API]
```

## Authentication & Security

GitHub Actions authenticates to Google Cloud using Workload Identity Federation (WIF) and OpenID Connect (OIDC).

This approach eliminates the need to store permanent Google Cloud service account keys in the GitHub repository.

A dedicated deployment service account is configured according to the principle of least privilege, using scoped Identity and Access Management (IAM) roles:

- Artifact Registry Writer
- Cloud Run Developer
- Service Account User
- Workload Identity User

Authentication and deployment are restricted to the designated GitHub repository and pushes to the `main` branch.

Temporary authentication files and local environment files are excluded through `.gitignore` and `.dockerignore`.

## Cost Management

The project is designed to minimize cloud infrastructure costs.

The following cost management measures are implemented:

- Serverless application hosting using Google Cloud Run.
- Automatic scaling based on incoming requests.
- A minimum of zero container instances, allowing the service to scale to zero when idle.
- Budget alerts to monitor cloud expenditure.
- A Cloud Run spending cap.
- Use of Google Cloud free-tier allowances and trial credits where applicable.

Cloud expenditure and Docker image storage are monitored to avoid unnecessary costs.

## Author          
Guillaume De Smedt
github: https://github.com/guillaumedesmedt1-blip
Linkedin: https://www.linkedin.com/in/guillaume-de-smedt-6387151bb/

