# Login Endpoint

## Overview
This document outlines the details of the login endpoint, including the request format, success and error responses, and status codes returned.

## Endpoint
`POST /api/login`

## Request Body
```json
{
    "username": "johndoe",
    "password": "s3cr3tp@ss"
}
```
## Responses

## Success Response
- Code 200 OK
- Content:
```json
{
    "message": "Login successful"
}
```
Indicates that a user was successfully authenticated

## Error Responses
- Code 400 bad Request
- Content: 
```json
{
    "Username": ["The Username field is required."],
    "Password": ["The Password field is required."]
}
```
Returns error messages related to model validation failures, such as missing required fields.

- Code 401
- Content: 
```json
{
    "message": "Username or password is incorrect"
}
```
Returned when the provided credentials do not match any user in the system or are incorrect.