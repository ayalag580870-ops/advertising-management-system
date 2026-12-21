export interface CustomerPayments {
    // [key: string]: string | number|Date|undefined; // הוספת אינדקס כללי לטיפול בשדות דינמיים

    customerId:number
    date: Date;
    userName: string;
    type_of_collection:string;
    sum:number;
    detiles:string;
  }