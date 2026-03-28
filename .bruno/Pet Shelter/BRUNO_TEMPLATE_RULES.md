# Bruno Request Template & Rules

## **Directory Structure**

```
Pet Shelter/
├── Animals/
│   ├── Tests/              # Multi-request test flows for Animals service
│   ├── Create Dog.yml      # Individual requests
│   ├── List Animals.yml
│   └── ...
├── Health/                # Health checks for each service
│   ├── PetsRegistry Ready.yml
│   ├── ShelterAdoption Ready.yml
│   └── EventEcho Health.yml
├── GlobalTests/           # Inter-service test flows
│   └── AdoptionFlow/      # Multi-service adoption flow
│       ├── 1 - Create Dog.yml
│       ├── 2 - Get Adoptables.yml
│       ├── 3 - Complete Adoption.yml
│       └── 4 - Get Animal (verify Adopted).yml
├── environments/
│   └── local.yml
└── opencollection.yml
```

## **Template for New Bruno Requests**

```yaml
info:
  name: Request Name
  type: http
  seq: [next_number]

http:
  method: [GET|POST|PUT|DELETE|PATCH]
  url: "{{baseUrl}}/path/to/endpoint"
  # For GET requests with query params:
  params:
    - name: paramName
      value: "defaultValue"
      type: query
  # For POST/PUT requests with JSON body:
  body:
    type: json
    data: |-
      {
        "key": "value"
      }
  # For POST/PUT requests with form data:
  body:
    type: form-urlencoded
    data:
      - name: fieldName
        value: "fieldValue"
      - name: variableField
        value: "{{variableName}}"  # ✅ Use double quotes around variables
  auth: inherit  # Always include this!

runtime:
  scripts:
    # For setting variables from response:
    - type: after-response
      code: |-
        if (res.body && res.body.id) {
          bru.setVar("animalId", res.body.id);
        }
    # For modifying request before sending:
    - type: before-request
      code: |-
        var animalId = bru.getVar("animalId");
        req.setHeader("X-Debug-AnimalId", animalId);
        req.setBody(JSON.stringify({ animalId: animalId }));

tests:
  script:
    - res.expect.status(200);
    - res.expect.body("items").to.be.an("array");
    - bru.setVar("variableName", res.body.field);
    - expect(bru.getVar("variableName")).to.equal(res.body.field);

settings:
  encodeUrl: true
  timeout: 0
  followRedirects: true
  maxRedirects: 5
```

## **Critical Rules for Bruno Requests**

### **⚠️ IMPORTANT: Form Data Variables**
❌ **WRONG - Causes [object Object] error:**
```yaml
body:
  type: form-urlencoded
  data:
    - name: username
      value: {{username}}        # Missing quotes!
```

✅ **CORRECT - Variables work properly:**
```yaml
body:
  type: form-urlencoded
  data:
    - name: username
      value: "{{username}}"        # ✅ Always use quotes!
    - name: password
      value: "{{password}}"          # ✅ Always use quotes!
```

**Why this happens**: Bruno has a known issue where form data variables without quotes show as `[object Object]`. Always wrap variables in double quotes.

### **1. NEVER Use String Format for Form Data**
❌ **WRONG:**
```yaml
body:
  type: form-urlencoded
  data: |-
    key1=value1&key2=value2
```

✅ **CORRECT:**
```yaml
body:
  type: form-urlencoded
  data:
    - name: key1
      value: value1
    - name: key2
      value: value2
```

### **2. Always Include `auth: inherit`**
Every request must have `auth: inherit` to use collection-level authentication.

### **3. Headers Format**
Use array format for headers (only when needed):
```yaml
headers:
  - name: Header-Name
    value: header-value
    type: text
```

### **4. Query Parameters Format**
```yaml
params:
  - name: paramName
    value: "paramValue"
      type: query
```

### **5. Runtime Scripts**
#### **After Response (setting variables):**
```yaml
runtime:
  scripts:
    - type: after-response
      code: |-
        if (res.body && res.body.id) {
          bru.setVar("animalId", res.body.id);
          bru.setEnvVar("animalId", res.body.id);
        }
```

#### **Before Request (modifying request):**
```yaml
runtime:
  scripts:
    - type: before-request
      code: |-
        var animalId = bru.getVar("animalId") || bru.getEnvVar("animalId");
        req.setHeader("X-Debug-AnimalId", animalId);
        req.setBody(JSON.stringify({ animalId: animalId }));
```

### **6. Test Scripts Format**
```yaml
tests:
  script:
    - res.expect.status(200);
    - res.expect.status(201);
    - res.expect.body("field").to.be.a("string");
    - res.expect.body("field").to.equal("expectedValue");
    - res.expect.body("items").to.be.an("array");
    - bru.setVar("variableName", res.body.field);
    - expect(bru.getVar("variableName")).to.equal(res.body.field);
```

### **7. Variables**
Use double curly braces for variables: `{{variableName}}`

### **8. Sequence Numbers**
Use sequential numbers for `seq:` field to maintain order in Bruno.

## **Request Types**

### **GET Request**
```yaml
http:
  method: GET
  url: "{{baseUrl}}/api/endpoint"
  params:
    - name: skip
      value: "0"
      type: query
  auth: inherit
```

### **POST JSON Request**
```yaml
http:
  method: POST
  url: "{{baseUrl}}/api/endpoint"
  body:
    type: json
    data: |-
      {
        "field": "value"
      }
  auth: inherit
```

### **POST Form Request**
```yaml
http:
  method: POST
  url: "{{baseUrl}}/api/endpoint"
  body:
    type: form-urlencoded
    data:
      - name: field1
        value: value1
      - name: field2
        value: value2
  auth: inherit
```

### **PUT Request**
```yaml
http:
  method: PUT
  url: "{{baseUrl}}/api/endpoint/{{id}}"
  body:
    type: json
    data: |-
      {
        "field": "newValue"
      }
  auth: inherit
```

### **DELETE Request**
```yaml
http:
  method: DELETE
  url: "{{baseUrl}}/api/endpoint/{{id}}"
  auth: inherit
```

## **Multi-Request Test Flows**

### **Service-Specific Tests** (e.g., Animals/Tests/CreateDog/)
Create folder structure for related requests:
- `1 - Setup.yml` - Create test data
- `2 - Action.yml` - Perform main operation
- `3 - Verify.yml` - Verify results
- `4 - Cleanup.yml` - Clean up test data

### **Inter-Service Tests** (GlobalTests/)
For flows that span multiple services:
- Use runtime scripts to pass data between requests
- Include comprehensive verification steps
- Test complete business workflows

### **Flow Pattern Example:**
```yaml
# Request 1: Create resource
runtime:
  scripts:
    - type: after-response
      code: |-
        bru.setVar("resourceId", res.body.id);

# Request 2: Use resource in another service
http:
  url: "{{baseUrl}}/other-service/api/{{resourceId}}"

# Request 3: Verify final state
tests:
  script:
    - expect(bru.getVar("resourceId")).to.equal(res.body.id);
```

## **Health Checks Template**
```yaml
info:
  name: ServiceName Ready
  type: http
  seq: 1

http:
  method: GET
  url: "{{baseUrl}}/servicename/health"
  auth: inherit

tests:
  script:
    - res.expect.status(200);
    - res.expect.body("status").to.equal("Healthy");

settings:
  encodeUrl: true
  timeout: 0
  followRedirects: true
  maxRedirects: 5
```

## **Environment Variables Setup**
```yaml
name: local
variables:
  - name: baseUrl
    value: http://localhost:30880
    enabled: true
    secret: false
    type: text
  - name: keycloakUrl
    value: http://localhost:30880/keycloak/realms/pet-shelter
    enabled: true
    secret: false
    type: text
  - name: username
    value: testuser
    enabled: true
    secret: true
    type: text
  - name: password
    value: Password123!
    enabled: true
    secret: true
    type: text
```

## **Remember:**
- Follow this template exactly
- Never use string format for form data
- Always include `auth: inherit`
- Use proper array formats for headers, params, and form data
- **CRITICAL**: Always wrap form data variables in double quotes: `"{{variableName}}"`
- Organize flows in appropriate directories
- Use runtime scripts for data passing between requests
- Include comprehensive assertions in tests

## **Troubleshooting Common Issues**

### **Variables Show as [object Object]**
**Problem**: Form data variables appear as `[object Object]` in Bruno UI.
**Solution**: Always wrap variables in double quotes in form data:
```yaml
data:
  - name: username
    value: "{{username}}"  # ✅ Quotes required
```

### **Environment Variables Not Working**
**Problem**: Variables not resolving in requests.
**Solutions**:
1. Check environment is selected in Bruno UI (top-right dropdown)
2. Verify variables exist in Collection Settings → Environment Variables
3. Ensure variables are enabled (toggle switch on)
4. Restart Bruno completely
5. Use `bru.getEnvVar('varName')` in pre-request scripts if needed

### **Request Not Sending Form Data Correctly**
**Problem**: Form data not being sent as expected.
**Solutions**:
1. Use proper `type: form-urlencoded` with data array structure
2. Don't mix runtime scripts with form data structure
3. Use pre-request scripts only for dynamic modifications
