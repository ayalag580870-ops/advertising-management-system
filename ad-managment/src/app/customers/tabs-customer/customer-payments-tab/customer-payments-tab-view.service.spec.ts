import { TestBed } from '@angular/core/testing';

import { CustomerPaymentsTabViewService } from './customer-payments-tab-view.service';

describe('CustomerPaymentsTabViewService', () => {
  let service: CustomerPaymentsTabViewService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerPaymentsTabViewService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
