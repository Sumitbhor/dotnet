# Inventory Management System (Console Application)

## Industry Scenario

Build a console-based inventory system for a warehouse.

### Features

-   Add products
-   View products
-   Search products
-   Update stock
-   Sell products
-   Clone products
-   Store products in collections
-   Access products using an indexer

------------------------------------------------------------------------

# Folder Structure

``` text
InventoryManagement
│
├── Models
│   ├── Product.cs
│   ├── Electronics.cs
│   └── Grocery.cs
├── Interfaces
│   └── IInventory.cs
├── Services
│   └── Inventory.cs
└── Program.cs
```

# Concepts Covered

  Topic              Usage
  ------------------ --------------------------------------
  Class/Object       Product objects
  Constructors       Product creation
  Properties         Product details
  Encapsulation      Private fields + properties
  Inheritance        Electronics, Grocery inherit Product
  Virtual/Override   DisplayDetails()
  Interface          IInventory
  ICloneable         Clone product
  Collections        List`<Product>`{=html}
  Arrays             Product\[\]
  Jagged Arrays      Product\[\]\[\]
  Indexer            inventory\[index\]
  Object Methods     ToString()
  IEnumerable        foreach
  Enum               ProductCategory
  typeof             Display runtime type

# Menu

1.  Add Product
2.  View Products
3.  Search Product
4.  Update Stock
5.  Sell Product
6.  Clone Product
7.  Display Warehouse
8.  Access Product Using Indexer
9.  Show Product Type
10. Exit

# Classes

## Product

Properties: - Id - Name - Price - Quantity - Category

Methods: - DisplayDetails() - Sell() - AddStock() - Clone() - ToString()

## Electronics

Extra Property: - WarrantyYears

Overrides: - DisplayDetails()

## Grocery

Extra Property: - ExpiryDate

Overrides: - DisplayDetails()

## IInventory

Methods: - AddProduct() - RemoveProduct() - Search() - DisplayAll() -
UpdateStock()

## Inventory

Stores: - List`<Product>`{=html} - Product\[\] featuredProducts -
Product\[\]\[\] warehouse

# Project Flow

``` text
Start
  │
Main Menu
  │
Add Product
  │
Store in List<Product>
  │
Display / Search / Sell
  │
Update Quantity
  │
Clone Product
  │
Display Warehouse
  │
Exit
```

# Goal

Implement the project feature-by-feature instead of writing everything
at once. This project covers nearly all C# fundamentals learned so far
and uses an industry-oriented scenario.
