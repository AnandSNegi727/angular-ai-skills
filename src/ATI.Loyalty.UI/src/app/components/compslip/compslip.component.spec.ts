import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompslipComponent } from './compslip.component';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormsModule, NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { ATButtonModule } from '@aristocrat/components/atoms/button';
import { MatInputModule } from '@angular/material/input';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatOptionModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';

describe('CompslipComponent', () => {
  let component: CompslipComponent;
  let fixture: ComponentFixture<CompslipComponent>;

  let canvas: HTMLCanvasElement;
  let ctx: CanvasRenderingContext2D | null;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CompslipComponent],
      imports:[MatFormFieldModule,MatInputModule,ATButtonModule,FormsModule,BrowserAnimationsModule,
        MatOptionModule,MatSelectModule]
      
    });
    fixture = TestBed.createComponent(CompslipComponent);
    component = fixture.componentInstance;
 // Create a mock canvas element and context
 canvas = document.createElement('canvas');
 ctx = canvas.getContext('2d');

 // Attach the mock canvas to the DOM
 document.body.appendChild(canvas);

    component.DocNumber='<PrintTemplate>    <PrintSettings>      <Orientation>Landscape</Orientation>    </PrintSettings>    <DataList>      <Data X="30" Y="30" Font="Arial" Size="12" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="EXAMPLE COMP SLIP PLEASE UPDATE" />      <Data X="5" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="SerialNumber" Text="Document#: " />      <Data X="180" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssuedBy" Text="Issued By: " />      <Data X="285" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssueDate" Text="Date: " />      <Data X="385" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="IssueTime" Text=" Time: " />      <Data X="525" Y="75" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Text" DataItem="" Text="." />      <Data X="5" Y="105" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Name" Text="Player Name: " />      <Data X="285" Y="105" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Account" Text="Player Number: " />      <Data X="5" Y="130" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Outlet" Text="Outlet: " />      <Data X="285" Y="135" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Amount" Text="Maximum Value: " />      <Data X="55" Y="165" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="Number of Guests: 1" />      <Data X="60" Y="195" Font="Arial" Size="9" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Comments" Text="" />      <Data X="5" Y="220" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="Line" Text="Employee Sig:_____________________Auth:________________Customer Sig:_____________________" />      <Data X="65" Y="235" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="This comp is Non-Transferable and must be redeemed within 48 hours or comp is void." />      <Data X="125" Y="250" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="Customer must show valid picture ID upon request." />      <Data X="160" Y="266" Font="Arial" Size="7" Bold="1" Italics="0" ColorName="Black" Type="Database" DataItem="line" Text="Gratuity NOT Included. No Cash Value" />    </DataList>  </PrintTemplate>  '
    component.compSlipTemplate=component.DocNumber
    fixture.detectChanges();
  });

  afterEach(() => {
    // Clean up after each test
    document.body.removeChild(canvas);
  });

  it('should create', () => {   
    component.paperselectchange()
    component.closecompslippreview()
    expect(component).toBeTruthy();
  });
});
