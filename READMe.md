\# Syncfusion Grid Demo – InMemory Collection



\## Overview

This demo showcases the \*\*Syncfusion Blazor Grid\*\* component bound to a static in‑memory list.  

It is designed for teaching and onboarding, highlighting how to configure the grid, bind data, and enable common features.



---



\## Features

\- \*\*Cross‑platform Blazor Server app (.NET 8)\*\*

\- \*\*In‑memory data binding\*\* using a `List<Customer>`

\- \*\*Paging and sorting\*\* enabled out of the box

\- \*\*Strongly typed column definitions\*\* using `nameof()`

\- \*\*Clean modular Razor page\*\* (`InMemoryGrid.razor`) for curriculum reuse

\- \*\*Expandable\*\* to API‑backed or CRUD scenarios



---



\## Demo Page

\- `InMemoryGrid.razor`  

&nbsp; Displays a grid bound to a static list of customers with paging and sorting enabled.



\### Sample Code

```razor

<SfGrid DataSource="@customers" AllowPaging="true" AllowSorting="true">

&nbsp;   <GridColumns>

&nbsp;       <GridColumn Field=@nameof(Customer.Id) HeaderText="ID" Width="100" TextAlign="TextAlign.Center" />

&nbsp;       <GridColumn Field=@nameof(Customer.Name) HeaderText="Name" Width="150" />

&nbsp;       <GridColumn Field=@nameof(Customer.Email) HeaderText="Email" Width="200" />

&nbsp;       <GridColumn Field=@nameof(Customer.Country) HeaderText="Country" Width="150" />

&nbsp;   </GridColumns>

</SfGrid>



