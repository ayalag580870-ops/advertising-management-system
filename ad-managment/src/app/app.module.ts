import {NgModule } from '@angular/core';
import {BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HttpClientModule } from '@angular/common/http';
import { MaterialModule } from './material.module';
import { TableChargesComponent } from './table-charges/table-charges.component';
import { CollectionTableComponent } from './collection-table/collection-table.component';
import { FormsModule } from '@angular/forms';
import { PaymentComponent } from './payment/payment.component';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { CustomersComponent } from './customers/customers.component';
import { DialogAddCustomerComponent } from './customers/dialog-add-customer/dialog-add-customer.component';
import { TabsCustomerComponent } from './customers/tabs-customer/tabs-customer.component';
import { InnerCollectionComponent } from './inner-collection/inner-collection.component';
import { CustomerDetailsTabComponent } from './customers/tabs-customer/customer-details-tab/customer-details-tab.component';
import { CustomerCreditComponent } from './customer-credit/customer-credit.component';
import { ContentComponent } from './content/content.component';





@NgModule({
  declarations: [
    AppComponent,
    TableChargesComponent,
    CollectionTableComponent,
    PaymentComponent,
    CustomersComponent,
    DialogAddCustomerComponent,
    TabsCustomerComponent,
    InnerCollectionComponent,
    CustomerDetailsTabComponent,
    CustomerCreditComponent,
    ContentComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    HttpClientModule,
    MaterialModule,
    FormsModule,
    CommonModule,
    MatButtonModule,
    MatDialogModule,
    ReactiveFormsModule
  ],
  exports:[
    MaterialModule,
  ],


  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }

