import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CoachTeamsComponent } from './coach-teams.component';

describe('CoachTeamsComponent', () => {
  let component: CoachTeamsComponent;
  let fixture: ComponentFixture<CoachTeamsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CoachTeamsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CoachTeamsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
