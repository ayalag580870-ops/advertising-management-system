import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NewCustomerDetiles } from './new-customer-detiles-interface';

@Injectable({
  providedIn: 'root'
})
export class AddCustomerService {

  constructor(private httpPost: HttpClient) { }
   
  // AddCustomer(customerForm: NewCustomerDetiles): Observable<void> {
    // console.log(customerForm)
    // const headers = new HttpHeaders({
    //   'Content-Type': 'application/json'
    // });
    // const dataToSend = {
    //   ...customerForm,  // כל מאפייני ה-customerForm

    // };


    // console.log("check"+JSON.stringify(customerForm)); //
    // ,{ headers: headers }

  // const NewCustomerDetiles = {
  //       NewCustomerDetiles: {
  //         CustomerName: "John Doe",
  //         CustomerType: "1",
  //         Identification: "125478536",
  //         City: "aa",
  //         Street: "bb",
  //         HouseNumber: 123,
  //             NameForInvoice: "aa",
  //         CityForInvoice: "bb",
  //         StreetForInvoice: "cccc",
  //         HouseNumberForInvoice: "dd"
  //       },
  //        MeansCommunication: [
  //         {
  //           SelectMean: "מייל",
  //           Details:"ששש",
  //           Main: "0"
  //         }
  //       ]
  //     };
      // ?\{
// debugger
   
  AddCustomer(customerForm: NewCustomerDetiles): Observable<void>{
    
    // const newCustomerDetiles={
    //   customerName: "John Doe",
    //    customerType: "1",
    //    identification: "125478536",
    //    city: "aa",
    //    street: "bb",
    //    houseNumber: 123,
    //    meansCommunication: [
    //      {
    //        selectMean:1,
    //        details:"gnkogfghd",
    //        main: true
    //      }
    //    ],
    //    nameForInvoice: "aa",
    //    cityForInvoice: "bb",
    //    streetForInvoice: "cccc",
    //    houseNumberForInvoice: "12"
    //  }
    console.log(customerForm,'cuuu');
    debugger;
        return this.httpPost.post<void>(`http://localhost:5140/api/My/AddCustomer`, customerForm)
          // , {
          //   //  console.log("check"+JSON.stringify(customerForm)); //
          //   headers: {
          //     'Content-Type': 'application/json'
          //   }
          // }
           // console.log("check"+JSON.stringify(customerForm)); //
        // );
    
  }



      
      // return this.httpPost.post<any>(`http://localhost:5140/api/My/AddCustomer`, customerForm);
      

// return this.httpPost.post<any[]>(`http://localhost:5140/api/My/AddCustomer`, NewCustomerDetiles );
     
   

    // export interface NewCustomerDetiles {
    //   CustomerName:string;
    //   CustomerType:string;
    //   Identification:string;
    //   City:string;
    //   Street:string;
    //   HouseNumber:number;
    //   MeansCommunication:MeansCommunication[];
    //   NameForInvoice:string;
    //   CityForInvoice:string;
    //   StreetForInvoice:string;
    //   HouseNumberForInvoice:number;
    //  }



  }





