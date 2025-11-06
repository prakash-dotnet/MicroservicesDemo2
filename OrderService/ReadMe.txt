MicroServices Communication using HTTPClient in .NET Core
--------------------------------------------
This project demonstrates how to set up two microservices 
in .NET Core that communicate with each other using HTTPClient. 
The two services are "OrderService" and "ProductService".

Project Execution Steps:
-------------------------------
1. Go to Solution Explorer.

2. Right-click on the Solution -> Properties -> Common Properties ->Configure Startup Project
   --> Select "Multiple startup projects" and set "OrderService" and set "ProductService" to "Start".
   
3. Apply --> OK.

4. Run the solution (F5).

5. Use Postman or any API testing tool to test the endpoints.

6. ProductService Endpoints:
      - GET http://localhost:5001/api/Products
      - GET http://localhost:5001/api/Products/1

7. OrderService Endpoints:
   - GET http://localhost:5002/api/Orders/1 (this will communicate with another MicroService 
   called ProductService and it will place the order if Product Id exists)

8. Observe the logs in the console for both services to see the communication between them.


