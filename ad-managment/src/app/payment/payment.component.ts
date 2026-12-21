import {Component, EventEmitter, Inject, Output, TemplateRef, ViewChild} from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import {MatDialog, MatDialogRef, MAT_DIALOG_DATA} from '@angular/material/dialog';
import { OuterCollectionViewService } from '../collection-table/outer-collection-view.service';
import { OuterCollection } from '../collection-table/outer-interface-for-collection';
import { AddPaymentService } from './add-payment.service';


@Component({
  selector: 'payment-dialog',
  templateUrl: 'payment.component.html',
  styleUrls: ['./payment.component.css'],
})
export class PaymentComponent {
  @ViewChild('creditCardDialog') creditCardDialog!: TemplateRef<any>;
creditCardForm: FormGroup;

@ViewChild('chekDialog') chekDialog!: TemplateRef<any>;
chekForm: FormGroup;

@ViewChild('cashDialog') cashDialog!: TemplateRef<any>;

@ViewChild('customersCreditDialog') customersCreditDialog!: TemplateRef<any>;


//  @Output() dataChange = new EventEmitter<OuterCollection[]>();

constructor(private dialog: MatDialog,@Inject(MAT_DIALOG_DATA) public data: any,public dialogRef: MatDialogRef<PaymentComponent>,private add_payment:AddPaymentService,private getOuteCollectionView:OuterCollectionViewService) {
  // יצירת הטופס באמצעות FormControl
  this.creditCardForm = new FormGroup({
    endingCardNumber: new FormControl('', [Validators.required, Validators.minLength(4), Validators.maxLength(4),Validators.pattern('^[0-9]+$')]),
    cvv: new FormControl('', [Validators.required, Validators.minLength(3), Validators.maxLength(4),Validators.pattern('^[0-9]+$')]),
  });
  this.chekForm = new FormGroup({
    bankNumber: new FormControl('', [Validators.required, Validators.minLength(2), Validators.maxLength(2),Validators.pattern('^[0-9]+$')]),
    branchNumber: new FormControl('', [Validators.required, Validators.minLength(3), Validators.maxLength(3),Validators.pattern('^[0-9]+$')]),
    accountNumber:new FormControl('', [Validators.required, Validators.minLength(6), Validators.maxLength(10),Validators.pattern('^[0-9]+$')]),
    chekNumber:new FormControl('', [Validators.required, Validators.minLength(7), Validators.maxLength(7),Validators.pattern('^[0-9]+$')]),
  });
}

sharedPriceForPayment:number=this.data.sum
userId:number=1;
showCCCMessage:Boolean=false;


openCreditCardDialog(paymentMethod:number) {
const dialogRef=this.dialog.open(this.creditCardDialog);
dialogRef.afterClosed().subscribe(result => { 
  if (result=='payment') {
    this.AddPayment(this.data.customerId,this.sharedPriceForPayment,paymentMethod,'endingCardNumber'+this.creditCardForm.controls['endingCardNumber'].value+'cvv'+this.creditCardForm.controls['cvv'].value,this.userId)
    }
    });
}


openChekDialog(paymentMethod:number) {
 const dialogRef=this.dialog.open(this.chekDialog);
 dialogRef.afterClosed().subscribe(result => { 
  if (result=='payment') {
    this.AddPayment(this.data.customerId,this.sharedPriceForPayment,paymentMethod, 'bankNumber'+this.chekForm.controls['bankNumber'].value+'branchNumber'+this.chekForm.controls['branchNumber'].value+'accountNumber'+this.chekForm.controls['accountNumber'].value+'chekNumber'+this.chekForm.controls['chekNumber'].value,this.userId)
    }
    });
}

openCashDialog(paymentMethod:number) {
 const dialogRef=this.dialog.open(this.cashDialog);
  dialogRef.afterClosed().subscribe(result => { 
    if (result=='payment') {
      this.AddPayment(this.data.customerId,this.sharedPriceForPayment,paymentMethod, 'payment_by_cash',this.userId)
      }
      });
}

openCustomersCreditDialog(paymentMethod:number)
{
  const dialogRef=this.dialog.open(this.customersCreditDialog);
if(this.sharedPriceForPayment>this.data.creditCardBalance)
{
  this.showCCCMessage=true;
  this.sharedPriceForPayment=this.data.creditCardBalance
}


  dialogRef.afterClosed().subscribe(result => { 
    if (result=='payment') {
      this.AddPayment(this.data.customerId,this.sharedPriceForPayment,paymentMethod, 'payment_by_customer_credit',this.userId)
      }
      });
}


AddPayment(customerId:number,debitAmount:number, paymentMethod:number,details:string,userId:number)
{
 return this.add_payment.AddPaymentMethud(customerId,debitAmount,paymentMethod,details,userId).subscribe(value=>{console.log("addPayment_Success");},
 error=>{alert("addPayment_Faild")})
}
// this.UpdateData()

// UpdateData():void
// {
//   this.getOuteCollectionView.GetOuterCollectionView().subscribe(response => {
//     this.dataChange.emit(response);
//     console.log("sonOuterCollectionView_Succsess")
// },
// Error=>{alert("sonOuterCollectionView_Faild");}
//   );
// }
}



