# Engine3D

A lightweight 3D rendering engine built with C# and WPF, featuring a custom linear algebra library with decimal precision.

## Features

- **Custom Linear Algebra Library** - Complete vector, point, and matrix operations with decimal precision
- **Perspective Projection** - Realistic 3D to 2D projection with adjustable field of view
- **Backface Culling** - Efficient rendering by automatically hiding non-visible polygons
- **Real-time Rendering** - Interactive 3D meshes with smooth updates
- **Intuitive Controls** - WASD movement, mouse wheel zoom
- **High Precision** - Uses decimal types for accurate mathematical operations

## Getting Started

### Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.7.2
- Windows OS (WPF dependency)

### Installation

1. Clone the repository
```bash
git clone https://github.com/mrgyularabai/Engine3D.git
cd Engine3D
```

2. Open `Engine3D.sln` in Visual Studio

3. Build the solution (Ctrl + Shift + B)

4. Run the project (F5)

### Quick Start

```csharp
// Create a simple cube mesh
OzPloygon3D[] cubeSides = new OzPloygon3D[6]
{
    // Define six faces of the cube
    new OzPloygon3D(new OzPoint3D[4] {
        new OzPoint3D(-0.1M, -0.1M, 0),
        new OzPoint3D(-0.1M, 0.1M, 0),
        new OzPoint3D(0.1M, 0.1M, 0),
        new OzPoint3D(0.1M, -0.1M, 0)
    }, new OzVector3D(0, 0, -0.1M), height, width, zoom, camera),
};

OzMesh cube = new OzMesh(cubeSides, new OzVector3D(0, 0, 1M));
```

## Controls

| Key | Action |
|-----|--------|
| **W** | Move forward |
| **S** | Move backward |
| **A** | Move left |
| **D** | Move right |
| **Space** | Move up |
| **Left Shift** | Move down |
| **R** | Reset position |
| **Mouse Wheel** | Zoom in/out |

## Project Structure

```
Engine3D/
├── LinearAlgebraCsharpe/          # Linear algebra library
│   ├── OzVector.cs                # Base n-dimensional vector class
│   ├── OzVector2D.cs              # 2D vector specialization
│   ├── OzVector3D.cs              # 3D vector with cross/dot products
│   ├── OzPoint2D.cs               # 2D point structure
│   ├── OzPoint3D.cs               # 3D point with projection
│   ├── OzMatrix.cs                # Matrix transformations
│   └── OzVectorNumberOperations.cs # Utility functions
├── Engine3D/                      # 3D rendering engine
│   ├── OzMesh.cs                  # Mesh container
│   ├── OzPloygon3D.cs            # 3D polygon with culling
│   ├── OzPolygon2D.cs            # 2D polygon for rendering
│   └── MainWindow.xaml.cs         # WPF application logic
└── README.md
```

## Core Components

### Linear Algebra Library

#### OzVector
Base class for n-dimensional vectors with operations:
- Addition, subtraction, scalar multiplication/division
- Length calculation (cached for performance)
- Normalization

#### OzVector3D
3D vector extension with:
- Cross product (normal calculation)
- Dot product
- 3D to 2D perspective projection

#### OzMatrix
Matrix operations for transformations:
- Matrix-vector multiplication
- Rotation matrices

#### OzPoint2D / OzPoint3D
Point structures with:
- Vector addition/subtraction
- Implicit type conversions
- WPF Point conversion

### 3D Engine

#### OzMesh
Container for 3D meshes:
- Manages multiple polygons
- Position tracking
- Efficient update detection

#### OzPloygon3D
3D polygon with rendering logic:
- Backface culling using normals
- Camera-facing detection
- 3D to 2D projection

#### OzPolygon2D
WPF-based 2D polygon rendering:
- Screen-space representation
- Visual styling (fill and stroke)

## How to use

### Vector Operations

```csharp
// Create vectors
OzVector3D v1 = new OzVector3D(1, 0, 0);
OzVector3D v2 = new OzVector3D(0, 1, 0);

// Cross product
OzVector3D normal = v1.GetNormal(v2);

// Dot product
decimal dot = v1.DotProduct(v2);

// Normalize
v1.Normalise();

// Scalar operations
OzVector3D scaled = v1 * 2.5M;
OzVector3D sum = v1 + v2;
```

### Projection

```csharp
// Project 3D point to screen coordinates
OzPoint3D point3D = new OzPoint3D(x, y, z);
OzPoint2D screenPoint = point3D.Projection2D(
    height: 600,
    width: 800,
    zoom: 1.0M,
    Znear: 0.01M
);
```

### Matrix Transformations

```csharp
// Create rotation matrix (Y-axis)
double angle = 45 * Math.PI / 180;
OzMatrix rotator = new OzMatrix(new decimal[,] {
    {(decimal)Math.Cos(angle), 0, -(decimal)Math.Sin(angle)},
    {0, 1, 0},
    {(decimal)Math.Sin(angle), 0, (decimal)Math.Cos(angle)}
});

// Apply transformation
OzVector rotated = rotator * vector;
```

## Rendering Pipeline

1. **Scene Setup** - Create meshes with polygons and initial positions
2. **Update Loop** - Detect position/zoom changes
3. **Projection** - Convert 3D coordinates to 2D screen space
4. **Culling** - Hide back-facing polygons using normal vectors
5. **Rendering** - Draw visible polygons to WPF canvas

### Backface Culling Algorithm

```csharp
// Calculate surface normal
var line1 = point1 - point2;
var line2 = point1 - point3;
var normal = line1.GetNormal(line2);

// Check if facing camera
var vecPointToCam = camera - polygonPoint;
if (vecPointToCam.GetlengthSq() >= (vecPointToCam - normal).GetlengthSq())
{
    // Polygon is not visible
}
```

### Coordinate System
- **X-axis**: Right (+) / Left (-)
- **Y-axis**: Up (+) / Down (-)
- **Z-axis**: Forward (+) / Backward (-)

### Projection Formula
```
fieldOfView = tan(zoom / 2) / Z * 1.83
aspectRatio = width / height

screenX = (X * fieldOfView / aspectRatio + 1) * (width / 2)
screenY = (Y * fieldOfView + 1) * (height / 2)
```

### Minimum Z Distance
The engine enforces a minimum Z position of 0.2 to prevent objects from clipping through the camera plane.

## Contributing

Contributions are welcome! Here are some ways you can help:

- Report bugs and issues
- Suggest new features
- Improve documentation
- Submit pull requests

### Development Setup

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request


This project is licensed under the MIT License 
