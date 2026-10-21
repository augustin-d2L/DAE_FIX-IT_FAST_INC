```mermaid
flowchart LR
    %% ===== Acteurs =====
    Employee["👤 Employee"]
    Technician["👤 Technician"]
    Admin["👤 Admin"]
    LeadDirector["👤 Lead Director"]
    N1["👤 N1"]
    N2["👤 N2"]
    N3["👤 N3"]

    %% ===== Généralisations (héritage) =====
    N1 -.-> Technician
    N2 -.-> Technician
    N3 -.-> Technician
    Technician -.-> Employee
    Admin -.-> Employee
    LeadDirector -.-> Employee

    %% ===== Système =====
    subgraph Systeme["Système de gestion de tickets"]
        direction TB
        Login(["Log in"])
        CreateAccounts(["Create accounts"])
        ModifyAccounts(["Modify accounts"])
        CreateTicket(["Create a ticket"])
        ModifyTicketContent(["Modify a ticket's content"])
        TakeTicketFromPool(["Take a ticket from the pool"])
        AssignTicket(["Assign ticket to a person"])
        ChangeTicketLevel(["Change the level of a ticket"])
        ChangeTicketState(["Change the state of a ticket"])
    end

    %% ===== Associations =====
    Employee --- Login
    Employee --- ChangeTicketLevel
    Admin --- CreateAccounts
    Admin --- ModifyAccounts
    Technician --- ChangeTicketState
    Technician --- ModifyTicketContent
    N1 --- CreateTicket
    N2 --- TakeTicketFromPool
    N3 --- TakeTicketFromPool
    LeadDirector --- AssignTicket

    %% ===== Styles =====
    classDef actor fill:#f4f4f4,stroke:#333,stroke-width:1px
    classDef usecase fill:#e8f1ff,stroke:#3b6fb6,stroke-width:1px
    class Employee,Technician,Admin,LeadDirector,N1,N2,N3 actor
    class Login,CreateAccounts,ModifyAccounts,CreateTicket,ModifyTicketContent,TakeTicketFromPool,AssignTicket,ChangeTicketLevel,ChangeTicketState usecase
```