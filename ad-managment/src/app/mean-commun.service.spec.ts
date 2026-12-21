import { TestBed } from '@angular/core/testing';

import { MeanCommunService } from './mean-commun.service';

describe('meanCommunService', () => {
  let service: MeanCommunService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MeanCommunService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
