```mermaid

classDiagram

  class PermissionType {
    <<enumeration>>
  }

  class TicketType {
    <<enumeration>>
  }

  class TicketStatus {
    <<enumeration>>
  }

  class Role {
    -List~PermissionType~ permissions
  }
  
  class RoleConfiguration {
    +  public void Configure(EntityTypeBuilder~Role~ builder)
    - private void SeedUsers(EntityTypeBuilder~Role~ builder)
  }
  
  class UserConfiguration {
    +  public void Configure(EntityTypeBuilder~User~ builder)
    - private void SeedUsers(EntityTypeBuilder~User~ builder)
  }

  class IEntityTypeConfiguration~IdentityRole~ {
    <<interface>>
  }
  
   class IEntityTypeConfiguration~IdentityRole~ {
    <<interface>>
  }


  class User

  class Technician {
    -Ticket ticket
  }

  class Ticket {
    -UUID id
    -TicketType type
  }

  class PoolN2 {
    -sector
  }
  note for PoolN2 "The sector is a list that can be changed by admin"

  class PoolN3

  Role ..|> IEntityTypeConfiguration

  User --> Role
  Role --> PermissionType
  Ticket --> TicketType
  Ticket --> TicketStatus
    
```
