export interface Customers {
    // [key: string]: string | number|Date|undefined; // הוספת אינדקס כללי לטיפול בשדות דינמיים

    customerId:number
    customerName: string;
    contactDetails: string;
    generalAdCount:number;
    awaitingPublicationAdCount:number;
    debtForCustomer:number;
    customerCreditBalance:number;   
  }

    // sizeAndLocation: string;
    // price: number;