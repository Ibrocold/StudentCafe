package com.Ibrocold.WeatherStation;

public class CurrentConditionsDisplay implements WeatherObserver, DisplayElement {

        private float temperature;
        private float pressure;
        private float humidity;
        private WeatherData weatherdata;

        public CurrentConditionsDisplay(WeatherData weatherdata){
            this.weatherdata = weatherdata;
            weatherdata.registerObserver(this);
        }

        public void update(){
            this.temperature = weatherdata.getTemperature();
            this.humidity = weatherdata.getHumidity();
            this.pressure = weatherdata.getPressure();
            display();

        }

        public void display(){
            System.out.println("Current Conditions: " +
                    "Temperature is "+ temperature + "F degrees, "
                    + "Pressure is " + pressure + " and, "
                    + "Humidity is "+ humidity + "%");
        }
    }
