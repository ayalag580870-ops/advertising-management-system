import { TestBed } from '@angular/core/testing';

import { OuterApiService } from './outer-api';

describe('OuterApiService', () => {
  let service: OuterApiService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OuterApiService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
