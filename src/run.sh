#!/bin/bash

# Exit on error
set -e

# Function to kill processes on exit
cleanup() {
    echo "Shutting down services..."
    # Kill process groups instead of just the processes
    pkill -P $BACKEND_PID 2>/dev/null || true
    kill -TERM $BACKEND_PID 2>/dev/null || true
    pkill -P $FRONTEND_PID 2>/dev/null || true
    kill -TERM $FRONTEND_PID 2>/dev/null || true
    
    # Wait briefly to ensure processes terminate
    sleep 1
    
    # Force kill if still running
    kill -9 $BACKEND_PID 2>/dev/null || true
    kill -9 $FRONTEND_PID 2>/dev/null || true
    exit 0
}

# Set up trap for cleanup
trap cleanup EXIT INT TERM

# Start backend
echo "Starting backend..."
cd TaskTracker.API
dotnet tool restore
dotnet run &
BACKEND_PID=$!
cd ..

# Start frontend
echo "Starting frontend..."
cd TaskTracker.UI
pnpm i
npm start &
FRONTEND_PID=$!
cd ..

echo "Services started!"
echo "Backend running at: http://localhost:5000"
echo "Frontend running at: http://localhost:4200"
echo "Press Ctrl+C to stop all services"

# Wait for both processes
wait
