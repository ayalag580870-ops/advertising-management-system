import { MeansCommunication } from "./means-communication-interface";


export interface NewCustomerDetiles {
    customerName:string;
    customerType:string;
    identification:string;
    city:string;
    street:string;
    houseNumber:number;
    meansCommunication:MeansCommunication[];
    nameForInvoice:string;
    cityForInvoice:string;
    streetForInvoice:string;
    houseNumberForInvoice:string;
   }

