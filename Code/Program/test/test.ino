#include <Servo.h>

Servo servo2;  // create servo object to control a servo
Servo servo4;
Servo servo6;
Servo servo8;
Servo servo10;



int pos = 60;
int ui;
void setup() {

  Serial.begin(9600);

  servo2.attach(2);
  servo4.attach(4);
  servo6.attach(6);
  servo8.attach(8);
  servo10.attach(10);

  

}

void loop() {

  if (Serial.available() > 0) { //id data is available to read
    ui = Serial.read();

    if (ui == 97) { //a
      servo2.write(40);
      servo4.write(150);
      servo6.write(20);
      servo8.write(155);
      servo10.write(20);   //1
    }

    else if (ui == 98) { //b
      servo2.write(40);
      servo4.write(150);
      servo6.write(160);
      servo8.write(25);
      servo10.write(20);//2

    }

    else if (ui == 99) { //c
      servo2.write(155);
      servo4.write(20);
      servo6.write(20);
      servo8.write(155);
      servo10.write(20);   //3
    }

    else if (ui == 100) { //d
      servo2.write(155);
      servo4.write(20);
      servo6.write(160);
      servo8.write(25);
      servo10.write(160);

      delay(2000);

      servo2.write(155);
      servo4.write(150);
      servo6.write(160);
      servo8.write(25);
      servo10.write(160);
      delay(2000);


      servo2.write(155);
      servo4.write(150);
      servo6.write(20);
      servo8.write(25);
      servo10.write(160);
      delay(2000);


      servo2.write(155);
      servo4.write(150);
      servo6.write(20);
      servo8.write(155);
      servo10.write(160);
      delay(2000);


      servo2.write(155);
      servo4.write(150);
      servo6.write(20);
      servo8.write(155);
      servo10.write(20);
      delay(2000);

      
      
      
      servo2.write(40);
      servo4.write(150);
      servo6.write(20);
      servo8.write(155);
      servo10.write(20);//4

    }

    else if (ui == 101) { //e
      servo2.write(155);
      servo4.write(20);
      servo6.write(160);
      servo8.write(25);
      servo10.write(160);//5
    }

    


  }




}
