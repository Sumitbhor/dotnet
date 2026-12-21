# Architecture Diagram

This document describes the architecture and component relationships of the TypeScript insurance claim processing application. The current implementation is a console application with in-memory state and no implemented database or HTTP API.

## Application Architecture

<!-- mermaid-checked: no \n, no em-dash/en-dash, no {} in labels, subgraphs are id["label"], arrows are -->|"label"|, all subgraphs closed by end, ids unique -->
```mermaid
flowchart TD
    subgraph Entry["Application Entry Point"]
        Main["main.ts Console Workflow"]
    end
    subgraph Domain["Domain Models"]
        Customer["Customer"]
        Employees["Employee Roles"]
        Policies["Policy Hierarchy"]
        Claim["Claim"]
        Payment["Payment"]
    end
    subgraph Services["Business Services"]
        InsuranceService["InsuranceService"]
        Formatter["Amount Formatter"]
    end
    subgraph Data["In-Memory Data"]
        Memory[("Customer Policies, Claims and Payments")]
    end

    Main -->|"runs workflow"| Customer
    Main -->|"creates roles"| Employees
    Main -->|"creates policies"| Policies
    Main -->|"starts claim processing"| InsuranceService
    Customer -->|"stores and submits"| Claim
    Employees -->|"assesses and approves"| Claim
    Policies -->|"provides coverage"| Claim
    InsuranceService -->|"creates completed payment"| Payment
    Customer -->|"holds collections"| Memory
    InsuranceService -->|"stores payments"| Memory
    Claim -->|"format display data"| Formatter
    Payment -->|"format display data"| Formatter
```

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Runtime | Node.js | Environment dependent | Executes the console workflow |
| Language | TypeScript | 5.7 or later | Implements models and services |
| Module format | ECMAScript modules | ES2022 target | Defines Node.js imports and exports |
| Testing | Node.js test runner | Built-in | Runs unit tests |
| State | In-memory collections | Application lifetime | Stores customers, policies, claims and payments |

### Data Storage & External Services

The application currently stores domain objects in arrays held by `Customer` and `InsuranceService`. It does not use MySQL or another persistent database, and it has no live payment gateway integration. `main.ts` runs directly in the console.

### Key Architectural Decisions

- Uses inheritance for policy types and employee roles.
- Uses `InsuranceService` to coordinate claim assessment, approval and payment.
- Keeps validation and workflow operations in domain and service classes.

## Component Relationships

<!-- mermaid-checked: no \n, no em-dash/en-dash, no {} in labels, subgraphs are id["label"], arrows are -->|"label"|, all subgraphs closed by end, ids unique -->
```mermaid
flowchart LR
    subgraph CPresentation["Entry Point"]
        cMain["main.ts"]
    end
    subgraph CBusiness["Business Logic"]
        cCustomer["Customer"]
        cAgent["Agent"]
        cOfficer["ClaimsOfficer"]
        cManager["Manager"]
        cService["InsuranceService"]
    end
    subgraph CDomain["Domain Models"]
        cPolicy["Policy Hierarchy"]
        cClaim["Claim"]
        cPayment["Payment"]
    end
    subgraph CSupport["Support"]
        cFormatter["formatAmount"]
    end

    cMain -->|"sells policies"| cAgent
    cAgent -->|"purchases"| cCustomer
    cCustomer -->|"owns"| cPolicy
    cCustomer -->|"submits"| cClaim
    cMain -->|"processes claim"| cService
    cService -->|"assesses"| cOfficer
    cOfficer -->|"marks assessed"| cClaim
    cService -->|"approves"| cManager
    cManager -->|"marks approved"| cClaim
    cService -->|"creates"| cPayment
    cPayment -->|"references"| cClaim
    cPolicy -->|"limits claim amount"| cClaim
    cClaim -->|"formats values"| cFormatter
    cPayment -->|"formats values"| cFormatter
```

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| main.ts | Entry Point | Console workflow | Creates customers, employees, policies and executes the claim lifecycle |
| Customer | Business Logic | Domain class | Owns policies and claims, validates purchases and submissions |
| Agent | Business Logic | Employee subtype | Sells policies to customers |
| ClaimsOfficer | Business Logic | Employee subtype | Changes submitted claims to assessed |
| Manager | Business Logic | Employee subtype | Approves assessed claims |
| InsuranceService | Business Logic | Service | Coordinates assessment, approval and payment processing |
| Policy | Domain Models | Abstract base class | Stores policy identity, premium and coverage |
| LifePolicy | Domain Models | Policy subtype | Applies the life insurance premium multiplier |
| HealthPolicy | Domain Models | Policy subtype | Applies the health insurance premium multiplier |
| MotorPolicy | Domain Models | Policy subtype | Applies the motor insurance premium multiplier |
| Claim | Domain Models | Domain class | Represents a customer claim and its workflow status |
| Payment | Domain Models | Domain class | Represents and processes a claim settlement |
| formatAmount | Support | Utility | Formats numeric amounts for console display |
