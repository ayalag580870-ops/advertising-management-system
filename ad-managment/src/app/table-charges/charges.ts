  export interface Charges {
    [key: string]: string | number|Date|undefined; // הוספת אינדקס כללי לטיפול בשדות דינמיים

    publicationDateId:number
    adId: number;
    publicationDate: Date;
    sizeAndLocation: string;
    price: number;
    customerName: string;
    contactDetails: string;
    editedPrice?: number;
  }