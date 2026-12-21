import {Component, OnInit} from '@angular/core';
import {MatDialog} from '@angular/material/dialog';
import { DialogAddCustomerComponent } from './dialog-add-customer/dialog-add-customer.component';
import {animate, state, style, transition, trigger} from '@angular/animations';
import { MatTableDataSource } from '@angular/material/table';
import { CustomersViewService } from './customers-view.service';
import { Customers } from './interface-customers';
import { CustomerCreditService } from './customer-credit.service';


@Component({
  selector: 'app-customers',
  templateUrl: './customers.component.html',
  styleUrls: ['./customers.component.css'],
  animations: [
    trigger('detailExpand', [
      state('collapsed', style({height: '0px', minHeight: '0'})),
      state('expanded', style({height: '*'})),
      transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
    ]),
  ],
})
export class CustomersComponent implements OnInit {
  dataSource: MatTableDataSource<Customers> = new MatTableDataSource();
  CUSTOMER_DATA:Customers[]=[];
  fieldsMap: { [key: string]: string };
  columnsToDisplay :string[];
  columnsToDisplayWithExpand :string[];
  expandedElement: string | null = null;




  constructor(private addCustomerdialog:MatDialog,private getCustomerView:CustomersViewService,customerCredit:CustomerCreditService) {
    this.fieldsMap = CUSTOMERS_FIELDS_MAP;
    this.columnsToDisplay = Object.keys(this.fieldsMap);
    this.columnsToDisplayWithExpand = [...this.columnsToDisplay, 'expand'];
  }

  ngOnInit(): void {
    this.getCustomerView.GetCustomersView().subscribe(value =>
    {this.CUSTOMER_DATA=value; 
     this.dataSource.data = this.CUSTOMER_DATA;
     
     console.log("customersView_Succsess")
   },
    Error=>{alert("customersView_Faild");}
    );
  }


addNewCustomer(){
  this.addCustomerdialog.open(DialogAddCustomerComponent)
  }

  getFieldLabel(field: string): string {
    return this.fieldsMap[field] || field;
  }



  }
  


  export const CUSTOMERS_FIELDS_MAP: { [key: string]: string } = {
    customerId:'קוד לקוח',
    customerName: 'שם לקוח',
    contactDetails: 'פרטי יצירת קשר',
    generalAdCount:'מספר מודעות כללי',
    awaitingPublicationAdCount:'מספר מודעות ממתינות לפרסום',
    debtForCustomer:'חוב',
    customerCreditBalance:'יתרת אשראי לקוחות'   
  };
  







