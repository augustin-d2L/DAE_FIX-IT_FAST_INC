# Technician Pannel
```mermaid

sequenceDiagram
    actor c as Customer
    actor n1 as Technician N1
    actor n2 as Technician N2
    actor n3 as Technician N3
    participant app as Ticket App
    participant db as MySQL Database

    Note over n1,db : Every action is saved, logged and emails the customer

    c ->> n1 : Call the support line
    n1 ->>+ app : Find or create the customer
    n1 ->> app : Create ticket (assigned to N1)
    app ->> db : Save ticket

    alt N1 can solve it
        n1 ->> app : Set ticket Resolved
        app ->> db : Update ticket
    else Needs N2
        n1 ->> app : Send to an N2 department pool
    end

    opt Ticket is in an N2 pool
        n2 ->> app : Take a ticket from the pool
        alt N2 can solve it
            n2 ->> app : Set ticket Resolved
            app ->> db : Update ticket
        else Too simple for N2
            n2 ->> app : Send back to the N1 who escalated it
        else Needs N3
            n2 ->> app : Send to the N3 pool
        end
    end

    opt Ticket is in the N3 pool
        n3 ->> app : Take a ticket from the pool
        alt N3 can solve it
            n3 ->> app : Set ticket Resolved
            app ->> db : Update ticket
        else Can be handled by N2
            n3 ->> app : Send back to the N2 who escalated it
        end
    end

    deactivate app
    
```
# Team Lead Pannel
```mermaid

sequenceDiagram
    actor tl as Team Lead (N1, N2 or N3)
    participant app as Ticket App
    participant db as MySQL Database

    Note over tl,db : Every change is logged. Status and assignment changes email the customer

    tl ->> app : Open team dashboard
    activate app
    app ->> db : Get tickets of the lead's level
    app -->> tl : Show tickets (unassigned, assigned, in progress, late)

    loop For each ticket to manage
        tl ->> app : Select a ticket
        alt Wrong level or department
            tl ->> app : Escalate, de-escalate or change department
            app ->> db : Update ticket
        else Wrong urgency
            tl ->> app : Change urgency level
            app ->> db : Update ticket
        else Ticket needs a technician
            tl ->> app : Assign to a technician of the team
            app ->> db : Assign ticket
        end
        app -->> tl : Show updated ticket
    end

    deactivate app
    
```
# Admin Pannel
```mermaid

sequenceDiagram
    actor a as Admin
    participant app as Ticket App
    participant db as MySQL Database

    Note over a,db : Every form is validated and every change is logged

    a ->> app : Launch the app
    activate app
    opt First launch (no admin account)
        app -->> a : Show admin creation form
        a ->> app : Fill username and password
        app ->> db : Save admin account (hashed password)
    end

    a ->> app : Log in
    app ->> db : Verify credentials and role
    break Invalid credentials
        app -->> a : Show error message
    end
    app -->> a : Show admin dashboard

    loop Until logout
        alt Manage employees
            a ->> app : Create, edit or reset password of an employee
            app -->> a : Show form
            a ->> app : Fill and save
            app ->> db : Save employee
            app -->> a : Show confirmation or errors
        else Manage ticket statuses
            a ->> app : Add or edit a status (FR and EN)
            app ->> db : Save status
            app -->> a : Show updated list
        else Manage urgency levels
            a ->> app : Add or edit an urgency level (FR and EN)
            app ->> db : Save urgency level
            app -->> a : Show updated list
        end
    end

    a ->> app : Log out
    deactivate app
    
```
