# Order Delivery System

Simulates delivery operations with vehicle assignment and tracking. Demonstrates dispatch logic, delivery status updates, and result tracking.

## Key Components
- **Models**: `Delivery` (delivery data), `Truck`, `Motorcycle` (vehicle types), `Result` (delivery outcome)
- **Services**: `DeliveryService` (core dispatch and tracking logic)

## Functionality
- Assign deliveries to vehicles based on capacity
- Update delivery status throughout process
- Track results (success/failure) for each delivery
- Supports vehicle routing simulation

## Usage
1. Create delivery records with source/destination 
2. Register available vehicles in system
3. Call DeliveryService.processDeliveries()
4. Monitor status updates and generated results