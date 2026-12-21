export interface CustomerDetiles {
    // [key: string]: string | number|Date|undefined; // הוספת אינדקס כללי לטיפול בשדות דינמיים

    customerId:number
    customerName: string;
    customerType: string;
    identification:string;
    street:string;
    city:string;
    houseNumber:number; 
    detilesInvoice:string;  
    contactDetails:string;
  }