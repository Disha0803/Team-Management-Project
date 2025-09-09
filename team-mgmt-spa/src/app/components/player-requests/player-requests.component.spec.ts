import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PlayerRequestsComponent } from './player-requests.component';

describe('PlayerRequestsComponent', () => {
  let component: PlayerRequestsComponent;
  let fixture: ComponentFixture<PlayerRequestsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PlayerRequestsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PlayerRequestsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
