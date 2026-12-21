import { TestBed } from '@angular/core/testing';

import { GetParamsService } from './get-params.service';

describe('GetParamsService', () => {
  let service: GetParamsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(GetParamsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
