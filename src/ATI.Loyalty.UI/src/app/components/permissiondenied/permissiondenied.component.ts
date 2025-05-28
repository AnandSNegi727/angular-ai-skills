import { Component, OnInit } from '@angular/core';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';

@Component({
  selector: 'app-permissiondenied',
  templateUrl: './permissiondenied.component.html',
  styleUrls: ['./permissiondenied.component.css']
})
export class PermissiondeniedComponent implements OnInit {
anand123($event: IFooterEvent) {
console.log($event)
}
handleClick($event: Event) {
console.log($event)
}
footerConfig: IFooter={
  buttons: [
    {
      label: 'Close',
      ariaLabel: 'Cancel Form',
      disabled: false,
      color: 'secondary',
      show: true,
      actionType: 'cancel',
      form: 'myForm',
      id: 'cancel',
      type: 'secondary',
      size: 'medium'
    },
    {
      label: 'Return to Home',
      ariaLabel: 'Submit Form',
      disabled: false,
      color: 'primary',
      show: true,
      actionType: 'submit',
      form: 'myForm',
      id: 'submit',
      type: 'primary',
      size: 'medium'
    },
  ],
};
  constructor() { }
  message: string = "This is a centered message!";
 onButtonClick(buttonType: string) {
   alert(`Button ${buttonType} clicked!`);  // Replace with your desired button logic
 }

  ngOnInit() {
     const divElement = document.getElementById('myDiv') as HTMLDivElement;
    const screenHeight = window.innerHeight;
    if (divElement != null && screenHeight>=900)
      divElement.style.height = '85vh';
    else  if (divElement != null && screenHeight<=1200)
      divElement.style.height = '80vh';
  }

}
