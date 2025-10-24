# Ant Demo Full-Stack Application

This project is a full-stack web app featuring a .NET 8 API backend and a React (NX) frontend. The backend services (API and PostgreSQL database) are managed by Docker, and the frontend can be served locally via Node.js. 

The purpose of this project is to showcase the Ant Design Table component with server-side sorting, filtering, and paging. 

## Prerequisites

Before you begin, ensure you have the following software installed:

* [Docker Desktop](https://www.docker.com/products/docker-desktop/)
* [Node.js](https://nodejs.org/) (which includes `npm` and `npx`)

## How to Run

You will need to run in two different terminals: one for the backend and one for the frontend.

### 1. Start the Backend (API & Database)

The backend and database run in Docker containers.

1.  Open a terminal in the project's root directory (the folder containing `docker-compose.yml`).
2.  Run the following command to build and start the containers in the background:

    ```bash
    docker-compose up -d --build
    ```

This command will:
* Build the .NET API Docker image.
* Start the API container, accessible at `http://localhost:8080`.
* Start the Postgres database container.
* Run the `init.sql` script to create and populate the database.

### 2. Start the Frontend (Client App)

The React app is served by the NX development server.

1.  Open a **second** terminal and navigate to the root of the project.
2.  Navigate into the client application's workspace directory:

    ```bash
    cd client/ant-demo-frontend
    ```

3.  Install the Node.js dependencies (only required the first time):

    ```bash
    npm install
    ```

4.  Serve the application (this assumes your NX app is named `client`):

    ```bash
    npx nx serve client
    ```

## Accessing the Application

Once both services are running, you can access the application in your browser:

* **Frontend Application:** `http://localhost:4200`
* **Backend API:** `http://localhost:8080/api/Attachments`
* **Backend Documentation:** `http://localhost:8080/swagger`