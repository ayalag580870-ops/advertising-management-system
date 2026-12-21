import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CustomerDetiles } from '../interface-customer-detiles-tab';

@Injectable({
  providedIn: 'root'
})
export class CustomerDetilesTabViewService {

  constructor(private httpGet:HttpClient) { }

  GetCustomerDetilesViewTab(customerId:number):Observable<CustomerDetiles[]>  {
  return this.httpGet.get<CustomerDetiles[]>(`http://localhost:5140/api/My/CustomerDetilesViewTab?customerId=${customerId}`)
    
 }
}


