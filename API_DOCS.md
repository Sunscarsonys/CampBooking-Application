# CampNest API Documentation

This document provides a detailed reference of all REST API endpoints exposed by the CampNest backend server. 

---

## Base URL & Protocols

During development, the API is available locally at:
*   **HTTP**: `http://localhost:5227/api`
*   **HTTPS**: `https://localhost:7198/api`
*   **Swagger Playground**: `/swagger` (e.g., `http://localhost:5227/swagger`)

### Global Headers

*   **Content Type**: All request payloads and response bodies use JSON (`application/json`).
*   **Authentication**: Secure endpoints require a JSON Web Token (JWT) sent via the `Authorization` header:
    ```http
    Authorization: Bearer <your_jwt_token_here>
    ```

---

## Authentication Endpoints (/api/Auth)

### 1. Register a New Account
Create a new camper user profile.

*   **URL**: `/api/Auth/register`
*   **Method**: `POST`
*   **Auth Requirement**: Open (Anonymous)
*   **Request Body (RegisterRequest)**:
    ```json
    {
      "fullName": "John Doe",
      "email": "user@campbooking.com",
      "phoneNumber": "555-0199",
      "password": "User@123",
      "confirmPassword": "User@123"
    }
    ```
*   **Response Body (AuthResponse - HTTP 200 Success)**:
    ```json
    {
      "isSuccess": true,
      "message": "User registered successfully.",
      "token": "eyJhbGciOi...",
      "expiration": "2026-07-07T20:34:23Z"
    }
    ```
*   **Response Body (AuthResponse - HTTP 400 Bad Request)**:
    ```json
    {
      "isSuccess": false,
      "message": "Passwords do not match.",
      "token": null,
      "expiration": null
    }
    ```

---

### 2. Login & Authenticate
Authenticate credentials to receive a JWT access token.

*   **URL**: `/api/Auth/login`
*   **Method**: `POST`
*   **Auth Requirement**: Open (Anonymous)
*   **Request Body (LoginRequest)**:
    ```json
    {
      "email": "user@campbooking.com",
      "password": "User@123"
    }
    ```
*   **Response Body (AuthResponse - HTTP 200 Success)**:
    ```json
    {
      "isSuccess": true,
      "message": "Login successful.",
      "token": "eyJhbGciOi...",
      "expiration": "2026-07-07T20:34:23Z"
    }
    ```
*   **Response Body (AuthResponse - HTTP 401 Unauthorized)**:
    ```json
    {
      "isSuccess": false,
      "message": "Invalid email or password.",
      "token": null,
      "expiration": null
    }
    ```

---

## Campsite Inventory Endpoints (/api/Camps)

### 1. Search Available Campsites
Retrieve available camp listings matching dates and capacity constraints.

*   **URL**: `/api/Camps`
*   **Method**: `GET`
*   **Auth Requirement**: Open (Anonymous)
*   **Query Parameters**:
    *   `checkIn` (date, optional, default: today): Start date of the planned stay (`YYYY-MM-DD`).
    *   `checkOut` (date, optional, default: tomorrow): End date of the planned stay (`YYYY-MM-DD`).
    *   `capacity` (integer, optional): Filter campsites capable of hosting at least this many guests.
    *   `page` (integer, optional, default: 1): Pagination index.
    *   `pageSize` (integer, optional, default: 10): Page sizing index.
*   **Response Body (HTTP 200 Success)**:
    ```json
    {
      "totalCount": 4,
      "page": 1,
      "pageSize": 10,
      "checkIn": "2026-07-12",
      "checkOut": "2026-07-17",
      "camps": [
        {
          "id": 1,
          "name": "Pine Crest Retreat",
          "description": "Nestled high up in Yosemite among towering pines. Perfect for small families seeking scenic trails and campfire stories.",
          "location": "Yosemite Valley, CA",
          "capacity": 4,
          "pricePerNight": 120.00,
          "imageUrl": "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4",
          "averageRating": 4.5,
          "ratingCount": 12
        }
      ]
    }
    ```
*   **Error Responses**:
    *   `400 Bad Request`: If `checkOut` date is on or before `checkIn`.
        ```json
        { "message": "Check-out date must be after check-in date." }
        ```

---

### 2. Get Campsite Details by ID
Retrieve information on a specific camp by integer primary key.

*   **URL**: `/api/Camps/{id}`
*   **Method**: `GET`
*   **Auth Requirement**: Open (Anonymous)
*   **Response Body (CampResponse - HTTP 200 Success)**:
    ```json
    {
      "id": 1,
      "name": "Pine Crest Retreat",
      "description": "Nestled high up in Yosemite...",
      "location": "Yosemite Valley, CA",
      "capacity": 4,
      "pricePerNight": 120.00,
      "imageUrl": "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4",
      "averageRating": 4.5,
      "ratingCount": 12
    }
    ```
*   **Error Responses**:
    *   `404 Not Found`:
        ```json
        { "message": "Camp not found." }
        ```

---

### 3. Get All Camps (Admin Panel)
Fetch a full raw listing of all campsites in the database for control screens.

*   **URL**: `/api/Camps/admin`
*   **Method**: `GET`
*   **Auth Requirement**: Authenticated (`Admin` role required)
*   **Response Body (HTTP 200 Success)**:
    ```json
    [
      {
        "id": 1,
        "name": "Pine Crest Retreat",
        "description": "...",
        "location": "Yosemite Valley, CA",
        "capacity": 4,
        "pricePerNight": 120.00,
        "imageUrl": "https://images.unsplash.com/...",
        "averageRating": 4.5,
        "ratingCount": 12
      }
    ]
    ```

---

### 4. Create Campsite Listing
Add a new campsite to the database.

*   **URL**: `/api/Camps`
*   **Method**: `POST`
*   **Auth Requirement**: Authenticated (`Admin` role required)
*   **Request Body (CreateCampRequest)**:
    ```json
    {
      "name": "Redwood Canopy Haven",
      "description": "Premium canvas glamping pods under the redwood forest stars.",
      "location": "Humboldt, CA",
      "capacity": 2,
      "pricePerNight": 140.00,
      "imageUrl": "https://images.unsplash.com/photo-example"
    }
    ```
*   **Response Body (HTTP 201 Created)**: Returns the saved CampResponse matching the schema of `GET /api/Camps/{id}`.

---

### 5. Update Campsite Listing
Edit parameters of an existing campsite.

*   **URL**: `/api/Camps/{id}`
*   **Method**: `PUT`
*   **Auth Requirement**: Authenticated (`Admin` role required)
*   **Request Body (UpdateCampRequest)**:
    ```json
    {
      "id": 5,
      "name": "Redwood Canopy Haven (Updated)",
      "description": "Premium canvas glamping pods under the redwood forest stars.",
      "location": "Humboldt, CA",
      "capacity": 3,
      "pricePerNight": 150.00,
      "imageUrl": "https://images.unsplash.com/photo-example"
    }
    ```
*   **Response Body (HTTP 200 Success)**: Returns the updated CampResponse.
*   **Error Responses**:
    *   `400 Bad Request`: If body ID and route ID do not match.
    *   `404 Not Found`: If the camp ID does not exist in the database.

---

### 6. Delete Campsite Listing
Remove a camp from the database.

*   **URL**: `/api/Camps/{id}`
*   **Method**: `DELETE`
*   **Auth Requirement**: Authenticated (`Admin` role required)
*   **Response (HTTP 204 No Content)**: Empty body returned on successful deletion.
*   **Error Responses**:
    *   `404 Not Found`: If the camp does not exist.

---

## Reservation Endpoints (/api/Bookings)

### 1. Create a Booking
Reserve a campsite for selected dates.

*   **URL**: `/api/Bookings`
*   **Method**: `POST`
*   **Auth Requirement**: Authenticated (Camper or Admin)
*   **Request Body (CreateBookingRequest)**:
    ```json
    {
      "campId": 1,
      "checkInDate": "2026-07-12",
      "checkOutDate": "2026-07-17",
      "billingAddress": "123 Adventure Lane, Seattle, WA",
      "phoneNumber": "555-0199",
      "couponCode": "CAMP20"
    }
    ```
*   **Response Body (BookingResponse - HTTP 201 Created)**:
    ```json
    {
      "id": 15,
      "bookingReference": "X8Y3Z2W9",
      "campId": 1,
      "campName": "Pine Crest Retreat",
      "pricePerNight": 120.00,
      "userId": "d748f219-c992-491c-8cb4-22d768be41fa",
      "userFullName": "John Doe",
      "checkInDate": "2026-07-12",
      "checkOutDate": "2026-07-17",
      "baseAmount": 600.00,
      "weekendSurcharge": 48.00,
      "discountAmount": 20.00,
      "totalAmount": 628.00,
      "billingAddress": "123 Adventure Lane, Seattle, WA",
      "phoneNumber": "555-0199",
      "status": "Confirmed",
      "ratingStars": null,
      "ratingReview": null,
      "createdAt": "2026-07-07T14:05:00Z"
    }
    ```
*   **Pricing Business Rules**:
    *   **Base Amount**: `pricePerNight` multiplied by `nights`.
    *   **Weekend Surcharge**: A **20% surcharge** is added on top of the base night cost for each night that falls on a **Friday, Saturday, or Sunday**.
    *   **Discount**: If a valid coupon is applied, the flat discount amount is subtracted from the total.
*   **Error Responses**:
    *   `400 Bad Request`: If there are overlapping reservations for the selected campsite, if dates are out of sequence, or if the coupon requirements (e.g. minimum stay nights) are not met.
    *   `404 Not Found`: If the target campsite doesn't exist.

---

### 2. Get Booking by Reference Code
Look up a reservation using its unique 8-character reference code (public check).

*   **URL**: `/api/Bookings/{reference}`
*   **Method**: `GET`
*   **Auth Requirement**: Open (Anonymous)
*   **Response Body (BookingResponse - HTTP 200 Success)**:
    ```json
    {
      "id": 15,
      "bookingReference": "X8Y3Z2W9",
      "campId": 1,
      "campName": "Pine Crest Retreat",
      "pricePerNight": 120.00,
      "userId": "d748...",
      "userFullName": "John Doe",
      "checkInDate": "2026-07-12",
      "checkOutDate": "2026-07-17",
      "baseAmount": 600.00,
      "weekendSurcharge": 48.00,
      "discountAmount": 20.00,
      "totalAmount": 628.00,
      "billingAddress": "123 Adventure Lane, Seattle, WA",
      "phoneNumber": "555-0199",
      "status": "Confirmed",
      "ratingStars": 5,
      "ratingReview": "Perfect retreat, love the towering pines!",
      "createdAt": "2026-07-07T14:05:00Z"
    }
    ```
*   **Error Responses**:
    *   `404 Not Found`: If the reference code does not map to any reservation.

---

### 3. Cancel Reservation
Cancel a booking using its reference code.

*   **URL**: `/api/Bookings/{reference}/cancel`
*   **Method**: `PUT`
*   **Auth Requirement**: Open (Anonymous / Request via user panel)
*   **Response Body (HTTP 200 Success)**:
    ```json
    { "message": "Booking has been successfully cancelled." }
    ```
*   **Cancellation Business Rules**:
    *   Only future bookings (Check-in date is strictly in the future) can be cancelled.
    *   Active/past bookings or already cancelled bookings throw an HTTP 400 Bad Request.
*   **Error Responses**:
    *   `400 Bad Request`: If the booking check-in date has already arrived, or the reservation is already cancelled.
    *   `404 Not Found`: If the reference code does not exist.

---

### 4. Get User Bookings
Retrieve a list of bookings made by the currently authenticated user.

*   **URL**: `/api/Bookings/user`
*   **Method**: `GET`
*   **Auth Requirement**: Authenticated (Camper)
*   **Response Body (HTTP 200 Success)**:
    ```json
    [
      {
        "id": 15,
        "bookingReference": "X8Y3Z2W9",
        "campId": 1,
        "campName": "Pine Crest Retreat",
        "checkInDate": "2026-07-12",
        "checkOutDate": "2026-07-17",
        "totalAmount": 628.00,
        "status": "Confirmed"
      }
    ]
    ```

---

### 5. Get All Bookings (Admin Panel)
Fetch a list of all bookings across the platform.

*   **URL**: `/api/Bookings`
*   **Method**: `GET`
*   **Auth Requirement**: Authenticated (`Admin` role required)
*   **Response Body (HTTP 200 Success)**: Returns a full JSON array of all BookingResponse elements.

---

## Coupon & Promo Code Endpoints (/api/Coupons)

### 1. Validate Promo Code
Validate a discount code prior to checkout.

*   **URL**: `/api/Coupons/validate/{code}`
*   **Method**: `GET`
*   **Auth Requirement**: Open (Anonymous)
*   **Response Body (HTTP 200 Success)**:
    ```json
    {
      "code": "SUMMER50",
      "discountAmount": 50.00,
      "minimumStayNights": 3
    }
    ```
*   **Error Responses**:
    *   `404 Not Found`: If the coupon code does not exist or is marked inactive.
        ```json
        { "message": "Invalid or expired coupon code." }
        ```

---

### 2. Get All Coupons (Admin Panel)
Fetch a list of all coupons configured in the system.

*   **URL**: `/api/Coupons`
*   **Method**: `GET`
*   **Auth Requirement**: Authenticated (`Admin` role required)
*   **Response Body (HTTP 200 Success)**:
    ```json
    [
      {
        "id": 1,
        "code": "CAMP20",
        "discountAmount": 20.00,
        "minimumStayNights": 2,
        "isActive": true
      }
    ]
    ```

---

### 3. Create Coupon (Admin Panel)
Create a new active coupon code in the system.

*   **URL**: `/api/Coupons`
*   **Method**: `POST`
*   **Auth Requirement**: Authenticated (`Admin` role required)
*   **Request Body (CreateCouponRequest)**:
    ```json
    {
      "code": "WINTER80",
      "discountAmount": 80.00,
      "minimumStayNights": 4
    }
    ```
*   **Response Body (HTTP 201 Created)**: Returns the saved Coupon entity.
*   **Error Responses**:
    *   `400 Bad Request`: If code name is empty or already registered.

---

## Review & Star Rating Endpoints (/api/Ratings)

### 1. Submit or Update a Review
Review a campsite stay. If a review has already been submitted by the user for this camp, it is updated.

*   **URL**: `/api/Ratings`
*   **Method**: `POST`
*   **Auth Requirement**: Authenticated (Camper)
*   **Request Body (AddRatingRequest)**:
    ```json
    {
      "campId": 1,
      "stars": 5,
      "review": "Wonderful pine forest experience! Highly recommend."
    }
    ```
*   **Response Body (RatingResponse - HTTP 200 Success)**:
    ```json
    {
      "id": 4,
      "campId": 1,
      "campName": "Pine Crest Retreat",
      "userId": "d748f219-c992-491c-8cb4-22d768be41fa",
      "userFullName": "John Doe",
      "stars": 5,
      "review": "Wonderful pine forest experience! Highly recommend.",
      "createdAt": "2026-07-07T14:35:10Z"
    }
    ```
*   **Rating Validation Rules**:
    *   `stars` must be an integer between 1 and 5.

---

### 2. Get Reviews for a Campsite
Get all submitted camper ratings and comments for a campsite.

*   **URL**: `/api/Ratings/camp/{campId}`
*   **Method**: `GET`
*   **Auth Requirement**: Open (Anonymous)
*   **Response Body (HTTP 200 Success)**:
    ```json
    [
      {
        "id": 4,
        "campId": 1,
        "campName": "Pine Crest Retreat",
        "userId": "d748...",
        "userFullName": "John Doe",
        "stars": 5,
        "review": "Wonderful pine forest experience!",
        "createdAt": "2026-07-07T14:35:10Z"
      }
    ]
    ```

---

### 3. Get Active User Reviews
Retrieve all reviews submitted by the authenticated user.

*   **URL**: `/api/Ratings/user`
*   **Method**: `GET`
*   **Auth Requirement**: Authenticated (Camper)
*   **Response Body (HTTP 200 Success)**:
    ```json
    [
      {
        "id": 4,
        "campId": 1,
        "campName": "Pine Crest Retreat",
        "userId": "d748...",
        "userFullName": "John Doe",
        "stars": 5,
        "review": "Wonderful pine forest experience!",
        "createdAt": "2026-07-07T14:35:10Z"
      }
    ]
    ```
