import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CustomerPayments } from '../interface-customer-payments';

@Injectable({
  providedIn: 'root'
})
export class CustomerPaymentsTabViewService {

  constructor(private httpGet:HttpClient) { }

  GetCustomerPaymentsViewTab(customerId:number):Observable<CustomerPayments[]>  {
    return this.httpGet.get<CustomerPayments[]>(`http://localhost:5140/api/My/CustomerPaymentsViewTab?customerId=${customerId}`)
 }
}