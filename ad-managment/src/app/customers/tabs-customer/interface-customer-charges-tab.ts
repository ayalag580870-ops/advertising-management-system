export interface CustomerCharges {
    // [key: string]: string | number|Date|undefined; // הוספת אינדקס כללי לטיפול בשדות דינמיים

    customerId:number
    adId: number;
    billingDate: Date;
    size:string;
    location:string;
    price:number;
    status:string;
  }