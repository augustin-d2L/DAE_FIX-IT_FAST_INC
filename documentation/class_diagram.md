```mermaid
classdiagram
  class Ticket {
    -TicketType type
  }

  class TicketType {
    <<enumeration>>
  }

  note "The sector is a list that can be changed by admin"
  class PoolN2 {
    -secteur
  }

  class PoolN3 {

  }
```
