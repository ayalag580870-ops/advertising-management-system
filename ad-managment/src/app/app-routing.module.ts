import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CollectionTableComponent } from './collection-table/collection-table.component';
import { AppComponent } from './app.component';
import { TableChargesComponent } from './table-charges/table-charges.component';
import { CustomersComponent } from './customers/customers.component';


const routes: Routes = [
      {path:'tableCharge',component:TableChargesComponent},
      {path:'collection',component:CollectionTableComponent},
      {path:'customers', component:CustomersComponent},
      {path:'**',component:TableChargesComponent},
      {path:'', component:TableChargesComponent}
    ,
 
];


@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
