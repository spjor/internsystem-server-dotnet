# User API Documentation

## Table of Contents

- [Register User](#register-user)
- [Update User](#update-user)

## Register User

### POST /user

Endpoint to register a new user.

**URL** : `/user`

**Method** : `POST`

**Auth required** : Yes

### Request

#### Headers

| Key            | Value            |
| -------------- | ---------------- |
| Content-Type   | application/json |

#### Body

```json
{
  "phone": "heldal.leonard@gmail.com",
  "name": "Leonard Heldal",
  "password": "yourpassword"
}
