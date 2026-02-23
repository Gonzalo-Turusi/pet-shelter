# Bruno – Pet Shelter API

## Cómo usar la colección

1. En Bruno: **Open Collection**.
2. Elige la carpeta **`Pet Shelter`** (ruta: `.bruno/Pet Shelter/`).
3. Selecciona el entorno **local** para usar `{{baseUrl}}` = `http://localhost:5000`.
4. Ejecuta los requests desde la carpeta **Animals**.

## Estructura

```
.bruno/
├── README.md
└── Pet Shelter/              ← Abre esta carpeta en Bruno
    ├── opencollection.yml
    ├── .gitignore
    ├── environments/
    │   └── local.yml         (baseUrl, baseUrlHttps)
    └── Animals/
        ├── folder.yml
        ├── List Animals.yml
        ├── Get Animal by Id.yml
        ├── Create Dog.yml
        ├── Create Cat.yml
        ├── Create Bird.yml
        ├── Update Dog.yml
        ├── Update Cat.yml
        ├── Update Bird.yml
        └── Change Status.yml
```

Formato: **OpenCollection YAML** (`.yml`). Es el que Bruno 3.1+ usa por defecto y permite importar y ejecutar la colección sin problemas.
