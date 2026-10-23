```mermaid
classDiagram
  class Ticket {
    -TicketType type
  }

  class TicketType {
    <<enumeration>>
  }

  note for PoolN2 "The sector is a list that can be changed by admin"
  class PoolN2 {
    -secteur
  }

  class PoolN3 {

  }
```
