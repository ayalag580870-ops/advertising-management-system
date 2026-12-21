import { TestBed } from '@angular/core/testing';

import { CustomersViewService } from './customers-view.service';

describe('CustomersViewService', () => {
  let service: CustomersViewService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomersViewService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
