import { Component, Input } from '@angular/core';
import { CustomerChargesTabViewService } from './customer-charges-tab/customer-charges-tab-view.service';
import { CustomerPaymentsTabViewService } from './customer-payments-tab/customer-payments-tab-view.service';
import { CustomerCharges } from './interface-customer-charges-tab';
import { CustomerPayments } from './interface-customer-payments';

@Component({
  selector: 'app-tabs-customer',
  templateUrl: './tabs-customer.component.html',
  styleUrls: ['./tabs-customer.component.css']
})
export class TabsCustomerComponent  {


constructor(private getCustomerChargesView:CustomerChargesTabViewService,private getCustomerPaymentsView:CustomerPaymentsTabViewService  )
{
}
CUSTOMER_CHARGES_DATA_ARRAY:CustomerCharges[]=[];
CUSTOMER_PAYMENTS_DATA_ARRAY:CustomerPayments[]=[];
@Input() customerId:number;

  ngOnInit(): void {
  this.getCustomerChargesView.GetCustomerChargesViewTab(this.customerId).subscribe(value =>
  {this.CUSTOMER_CHARGES_DATA_ARRAY=value; 
  console.log("customerChargesTabView_Success")
  console.log(this.CUSTOMER_CHARGES_DATA_ARRAY)
  },
  Error=>{alert("customerDetilesTabView_Faild");}
  );

  this.getCustomerPaymentsView.GetCustomerPaymentsViewTab(this.customerId).subscribe(value =>
    {this.CUSTOMER_PAYMENTS_DATA_ARRAY=value; 
    console.log("customerPaymentsTabView_Success")
    console.log(this.CUSTOMER_PAYMENTS_DATA_ARRAY)
    },
    Error=>{alert("customerPaymentsTabView_Faild");}
    );
  



  }











}
