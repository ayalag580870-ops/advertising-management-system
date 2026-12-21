import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CustomerCharges } from '../interface-customer-charges-tab';

@Injectable({
  providedIn: 'root'
})
export class CustomerChargesTabViewService {

  constructor(private httpGet:HttpClient) { }

  GetCustomerChargesViewTab(customerId:number): Observable<CustomerCharges[]>  {
    return this.httpGet.get<CustomerCharges[]>(`http://localhost:5140/api/My/CustomerChargesViewTab?customerId=${customerId}`)
 }
}
