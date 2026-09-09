package com.Ibrocold.WeatherStation;

import java.util.ArrayList;

public class WeatherData implements WeatherSubject{
    private float temperature;
    private float pressure;
    private float humidity;


    public ArrayList<WeatherObserver> weatherobservers;

    public WeatherData(){
        weatherobservers = new ArrayList<WeatherObserver>();
    }

    public void registerObserver(WeatherObserver weatherobserver){
        this.weatherobservers.add(weatherobserver);
    }

    public void removeObserver(WeatherObserver weatherobserver){
        weatherobservers.remove(weatherobserver);
    }

    public void notifyObservers(){
        for(WeatherObserver observer:weatherobservers){
            observer.update();
        }
    }

    public void measurementsChanged(){
        notifyObservers();
    }

    public void setMeasurements(float temperature, float humidity, float pressure){
        this.temperature = temperature;
        this.humidity = humidity;
        this.pressure = pressure;
        measurementsChanged();
    }

    public float getTemperature(){
        return this.temperature;
    }
    public float getHumidity(){
        return this.humidity;
    }
    public float getPressure(){
        return this.pressure;
    }
}
