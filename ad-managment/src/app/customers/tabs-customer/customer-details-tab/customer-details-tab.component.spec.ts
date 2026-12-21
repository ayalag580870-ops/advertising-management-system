import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomerDetailsTabComponent } from './customer-details-tab.component';

describe('CustomerDetailsTabComponent', () => {
  let component: CustomerDetailsTabComponent;
  let fixture: ComponentFixture<CustomerDetailsTabComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CustomerDetailsTabComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomerDetailsTabComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
