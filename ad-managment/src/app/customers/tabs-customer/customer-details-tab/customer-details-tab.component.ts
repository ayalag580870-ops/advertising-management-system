import { Component, Input } from '@angular/core';
import { CustomerDetiles } from '../interface-customer-detiles-tab';
import { CustomerDetilesTabViewService } from './customer-detiles-tab-view.service';

@Component({
  selector: 'app-customer-details-tab',
  templateUrl: './customer-details-tab.component.html',
  styleUrls: ['./customer-details-tab.component.css']
})
export class CustomerDetailsTabComponent {

  constructor(private getCustomerDetilesView:CustomerDetilesTabViewService )
{
}
CUSTOMER_DETAILES_DATA_ARRAY:CustomerDetiles[]=[];
@Input() customerId:number;

  ngOnInit(): void {
  this.getCustomerDetilesView.GetCustomerDetilesViewTab(this.customerId).subscribe(value =>
  {this.CUSTOMER_DETAILES_DATA_ARRAY=value; 
  console.log("customerDetilesTabView_Success")
  console.log(this.CUSTOMER_DETAILES_DATA_ARRAY)
  },
  Error=>{alert("customerDetilesTabView_Faild");}
  );


  }


}
