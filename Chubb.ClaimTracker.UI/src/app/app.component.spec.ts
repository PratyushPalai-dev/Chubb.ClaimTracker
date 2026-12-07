
/// <reference types="jasmine" />

import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { AppComponent } from './app.component';

describe('AppComponent', () => {

  let fixture: ComponentFixture<AppComponent>;
  let component: AppComponent;

  beforeEach(async () => {

    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations()
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();

  });

  it('should create the application', () => {
    expect(component).toBeTruthy();
  });

  it('should display the Chubb brand', () => {

    const compiled = fixture.nativeElement as HTMLElement;

    expect(
      compiled.querySelector('.brand-name')?.textContent
    ).toContain('CHUBB');

  });

  it('should display the adjuster and customer navigation links', () => {

    const compiled = fixture.nativeElement as HTMLElement;
    const navigation = compiled.querySelector('nav');

    expect(navigation?.textContent).toContain('Adjuster Portal');
    expect(navigation?.textContent).toContain('Customer Portal');

  });

});
