
# 🏢 מערכת לניהול דירות תיווך  
**API Design – ללא ישות ביקור**

מערכת לניהול דירות עבור חברת תיווך.  
המערכת מאפשרת לנהל דירות, סוכני תיווך ולקוחות, כולל פעולות CRUD ופעולות נוספות ייעודיות.

---

## 📌 ישויות במערכת
- **Property (דירה)**
- **Agent (סוכן תיווך)**
- **Client (לקוח)**

---

# 🛣️ API ROUTES

## 1. 🏠 Property — דירה

### שליפת רשימת דירות  
`GET /api/properties`

### שליפת דירה בודדת  
`GET /api/properties/{id}`

### הוספת דירה  
`POST /api/properties`

### עדכון דירה  
`PUT /api/properties/{id}`

### מחיקת דירה  
`DELETE /api/properties/{id}`

### פעולה נוספת: חיפוש דירות  
`GET /api/properties/search?...`

---

## 2. 👔 Agent — סוכן תיווך

### שליפת רשימת סוכנים  
`GET /api/agents`

### שליפת סוכן  
`GET /api/agents/{id}`

### הוספת סוכן  
`POST /api/agents`

### עדכון סוכן  
`PUT /api/agents/{id}`

### מחיקת סוכן  
`DELETE /api/agents/{id}`

### פעולה נוספת: דירות שבאחריות הסוכן  
`GET /api/agents/{id}/properties`

---

## 3. 👤 Client — לקוח

### שליפת רשימת לקוחות  
`GET /api/clients`

### שליפת לקוח  
`GET /api/clients/{id}`

### הוספת לקוח  
`POST /api/clients`

### עדכון לקוח  
`PUT /api/clients/{id}`

### מחיקת לקוח  
`DELETE /api/clients/{id}`

### פעולה נוספת: דירות שהלקוח התעניין בהן  
`GET /api/clients/{id}/interests`

---

