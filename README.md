# OTP Sender API

## Overview
OTP Sender API is a secure transaction verification API designed to generate and validate One-Time Passwords (OTP) for financial transactions. The system integrates with core banking infrastructure to ensure secure transaction authorization for both local and diaspora users.

The API supports OTP delivery via SMS and Email and includes API key authentication for secure access.

?? Note: The production version of this system is deployed on-premise within a fintech environment. This repository contains a simplified/mocked version for demonstration purposes.

---

## Key Features

• Secure OTP generation for transaction authorization  
• OTP verification endpoint for validating transactions  
• SMS notification integration  
• Email notification support  
• API key authentication for client applications  
• Designed for integration with Core Banking Applications (CBA)  
• Built with security-first design for financial systems  

---

## Technology Stack

Backend:
- ASP.NET Core Web API
- C#
- Entity Framework Core

Security:
- API Key Authentication
- Secure OTP generation and validation logic

Messaging:
- SMS Notification Service
- Email Notification Service

---

## Architecture

Client Application  
?  
API Gateway / API Key Validation  
?  
OTP Generation Service  
?  
Notification Service (SMS / Email)  
?  
OTP Verification Service  

---

## API Endpoints

### Generate OTP

POST /api/otp/generate

Description:
Generates a secure OTP for transaction verification.

---

### Verify OTP

POST /api/otp/verify

Description:
Validates the OTP provided by the user before completing a transaction.

---

## Security

The API implements multiple security mechanisms:

- API Key Authentication
- Secure OTP generation
- Expiration control for OTP validity
- Request validation

These measures ensure that transaction authorization remains protected against unauthorized access.

---

## Deployment

Production Deployment:
On-premise deployment within a fintech infrastructure.

This repository contains a **mocked version** of the service used for portfolio demonstration while preserving confidentiality of the production system.

---

## Author

DevA100