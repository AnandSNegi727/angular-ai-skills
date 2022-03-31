// JavaScript Document

function toggle() {
	var ele = document.getElementById("search-advance");
	var ico = document.getElementById("t-icon");
	var tico = document.getElementById("toggle-icon");
	
	if(ele.style.display == "block") {
    		ele.style.display = "none";
			ico.style.background ='url(images/icon-expand.png) no-repeat' ;
			tico.style.padding ="20px 0px 0px 0px";
  	}
	else {
		ele.style.display = "block";
		ico.style.background ='url(images/icon-collapse.png) no-repeat' ;
		tico.style.padding ="30px 0px 0px 0px";
	}
}


function toggle1(navid) {
	var subNav = document.getElementById("sub-nav-" + navid);
	var mainNav = document.getElementById("main-nav-" + navid);
	if(subNav.style.display == "block") {
    		subNav.style.display = "none";
			mainNav.style.background ='url(images/icon-expand.png) no-repeat 200px 18px';
			mainNav.style.borderTop = '5px solid';
			mainNav.className += "border-color bg-color";
  	}	
	else {
		subNav.style.display = "block";
		mainNav.style.background ='url(images/icon-collapse.png) no-repeat 200px 18px' ;
		mainNav.style.borderTop='5px solid'; 
		mainNav.className += "border-color bg-color";
	}
} 