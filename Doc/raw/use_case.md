```mermaid
flowchart LR
    %% ===== Actors =====
    Employee["👤 Employee"]
    Admin["👤 Admin"]
    TeamLead["👤 Team Lead"]
    Technician["👤 Technician"]
    N1["👤 N1"]
    N2["👤 N2"]
    N3["👤 N3"]

    %% ===== Generalizations (solid arrow = "is a") =====
    N1 --> Technician
    N2 --> Technician
    N3 --> Technician
    Technician --> Employee
    TeamLead --> Employee
    Admin --> Employee

    %% ===== System =====
    subgraph System["Ticket management system"]
        direction TB
        Login(["Log in"])
        SearchTickets(["Search and view tickets"])
        ManageAccounts(["Manage employee accounts (create, edit, reset password)"])
        ManageSettings(["Manage statuses and urgency levels"])
        CreateTicket(["Create a ticket"])
        FindCustomer(["Find or create a customer"])
        TakeTicket(["Take a ticket from a pool"])
        UpdateTicket(["Add notes and change ticket state"])
        ChangeLevel(["Escalate or de-escalate a ticket"])
        AssignTicket(["Assign a ticket to a technician"])
        ChangeUrgency(["Change ticket urgency"])
    end

    %% ===== Associations =====
    Employee --- Login
    Employee --- SearchTickets
    Admin --- ManageAccounts
    Admin --- ManageSettings
    Technician --- UpdateTicket
    Technician --- ChangeLevel
    N1 --- CreateTicket
    N2 --- TakeTicket
    N3 --- TakeTicket
    TeamLead --- AssignTicket
    TeamLead --- ChangeUrgency
    TeamLead --- ChangeLevel

    %% ===== Include =====
    CreateTicket -.->|«include»| FindCustomer
```
