```mermaid

classDiagram

 %% User
  class PermissionType {
    <<enumeration>>
  }
  
  class District {
    + title:string
  }
  
    class Role {
    + name:string
    + level:int
    + permissions:List~PermissionType~
    + Role(string name, List~PermissionType~ permissions)
    + hasPermission(PermissionType permission) : bool
  }
  
    class RoleConfiguration {
    + void Configure(EntityTypeBuilder~Role~ builder)
    - void SeedUsers(EntityTypeBuilder~Role~ builder)
  }
 
  
    class User {
    - isAdmin:bool
    + email:string
    + User(string email, bool isAdmin)
    + hasPermission(PermissionType permission) : bool
  }
  
    class UserConfiguration {
    + void Configure(EntityTypeBuilder~User~ builder)
    - void SeedUsers(EntityTypeBuilder~User~ builder)
  }
  
  class IdentityUser {
    <<interface>>
  }
  
  class IEntityTypeConfiguration {
    <<interface>>
  }
  

 %% Ticket
  class TicketUrgency {
    + TicketUrgency(string name)
    + name:string
  }

  class TicketStatus {
    + TicketStatus(string name)
    + name:string
    + color:string
  }

   class Ticket {
    + id:int
    + title:String
    + description:string
    + createdAt:DateTime
    + updatedAt:DateTime
    + level :int
  }

   class Comment {
    + id:int
    + content:string
    + postedAt:DateTime
    + isUseful:bool
   }
  %% Company
  class Client {
    + Client(string name)
    + name:string
    + email:string
  }
  
  class Company {
    + Company(string name, string address, List~CompanyDomain~ domains)
    + name:string
    + address:string
    + HasDomain(string domain)
    }
    
    class CompanyDomain {
    + CompanyDomain(string domain)
    + domain:string
  }

 %% Services
 class TicketService {
    + GetAllTickets()
    + SearchTicket(int level, string district, string TicketUrgency, string status)
    + CreateTicket(Ticket ticket)
    + EditTicket(int id,Ticket ticket)
    + AssignTicket(Ticket ticket,User user)
    + SetTicketStatus(int id,TicketStatus status)
    + SetTicketUrgency(int id,TicketUrgency Urgency) 
 }

%% Associations
  RoleConfiguration ..|> IEntityTypeConfiguration
  Role "*" --> "*" PermissionType
  User ..|> IdentityUser
  UserConfiguration ..|> IEntityTypeConfiguration
  User "*" --> "*" Role
  User "0..*" --> "0..*" District
  
  Ticket "*" --> "1" TicketUrgency
  Ticket "*" --> "1" TicketStatus
  Ticket "*" --> "1" Client
  Ticket "*" --> "0..1" User : assignedTo
  Ticket "0..n" --> "0..1" District
  Ticket "1" --> "0..*" Comment
  User "1" --> "0..*" Comment
  
  Client "*" --> "1" Company
  Company "1" *-- "*" CompanyDomain
```